using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public class DishRepository : AbstractRepository, IDishRepository
{
    public DishRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<Dish?> GetByIdAsync(int dishId)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync();

        const string sql = """
            select DishID, DishCategoryID, DishName, DishDescription, UnitPrice, IsAvailable
            from Dishes
            where DishID = @DishID;

            select IngredientID, DisplayOrder
            from DishIngredients
            where DishID = @DishID
            order by DisplayOrder asc;
            """;

        using var multi = await conn.QueryMultipleAsync(sql, new { DishID = dishId });

        var dishData = await multi.ReadSingleOrDefaultAsync<Dish>();

        if (dishData is null)
        {
            return null;
        }

        // Dapper mappa direttamente sul record DishIngredient(int IngredientID, int DisplayOrder)
        var ingredients = await multi.ReadAsync<DishIngredient>();

        return Dish.Rehydrate(
            dishData.DishID,
            dishData.DishCategoryID,
            dishData.DishName,
            dishData.DishDescription,
            dishData.UnitPrice,
            dishData.IsAvailable,
            ingredients
        );
    }

    public async Task<int> AddAsync(Dish dish)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync();
        using var transaction = conn.BeginTransaction();

        try
        {
            const string insertDishSql = """
                insert into Dishes (DishCategoryID, DishName, DishDescription, UnitPrice, IsAvailable)
                output INSERTED.DishID
                values (@DishCategoryID, @DishName, @DishDescription, @UnitPrice, @IsAvailable);
                """;

            var newDishId = await conn.ExecuteScalarAsync<int>(
                insertDishSql,
                new
                {
                    dish.DishCategoryID,
                    dish.DishName,
                    dish.DishDescription,
                    dish.UnitPrice,
                    dish.IsAvailable
                },
                transaction
            );

            if (dish.Ingredients.Any())
            {
                const string insertIngredientSql = """
                    insert into DishIngredients (DishID, IngredientID, DisplayOrder)
                    values (@DishID, @IngredientID, @DisplayOrder);
                    """;

                var ingredientRows = dish.Ingredients.Select(i => new
                {
                    DishID = newDishId,
                    i.IngredientID,
                    i.DisplayOrder
                });

                await conn.ExecuteAsync(insertIngredientSql, ingredientRows, transaction);
            }

            transaction.Commit();
            return newDishId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task UpdateAsync(Dish dish)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync();
        using var transaction = conn.BeginTransaction();

        try
        {
            const string updateDishSql = """
                update Dishes
                set DishCategoryID = @DishCategoryID,
                    DishName = @DishName,
                    DishDescription = @DishDescription,
                    UnitPrice = @UnitPrice,
                    IsAvailable = @IsAvailable
                where DishID = @DishID;
                """;

            await conn.ExecuteAsync(
                updateDishSql,
                new
                {
                    dish.DishID,
                    dish.DishCategoryID,
                    dish.DishName,
                    dish.DishDescription,
                    dish.UnitPrice,
                    dish.IsAvailable
                },
                transaction
            );

            // Sincronizzo gli ingredienti: elimino le vecchie associazioni e reinserisco lo stato attuale dell'entità
            await conn.ExecuteAsync(
                "delete from DishIngredients where DishID = @DishID;",
                new { dish.DishID },
                transaction
            );

            if (dish.Ingredients.Any())
            {
                const string insertIngredientSql = """
                    insert into DishIngredients (DishID, IngredientID, DisplayOrder)
                    values (@DishID, @IngredientID, @DisplayOrder);
                    """;

                var ingredientRows = dish.Ingredients.Select(i => new
                {
                    dish.DishID,
                    i.IngredientID,
                    i.DisplayOrder
                });

                await conn.ExecuteAsync(insertIngredientSql, ingredientRows, transaction);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(int dishId)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync();

        // Grazie a ON DELETE CASCADE su FK_DishesIngredients_Dishes, SQL Server elimina in automatico le righe figlie.
        // Se invece il piatto è già presente in OrderLines, SQL Server solleverà una SqlException proteggendo lo storico.
        const string sql = "delete from Dishes where DishID = @DishID;";
        await conn.ExecuteAsync(sql, new { DishID = dishId });
    }
}
