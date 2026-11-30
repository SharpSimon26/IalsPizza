using Dapper;
using IalsPizza.Domain.Entities;
using DomainDish = IalsPizza.Domain.Entities.Dish;
using DataDish = IalsPizza.Infrastructure.DataModels.Dish;
using IalsPizza.Infrastructure.Database;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public class DishRepository : AbstractRepository, IDishRepository
{
    public DishRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<DomainDish?> GetByIdAsync(int dishId)
    {
        using IDbConnection conn = connectionFactory.CreateConnection();

        const string sql = """
            SELECT DishID, DishCategoryID, DishName, DishDescription, UnitPrice, IsAvailable
            FROM Dishes
            WHERE DishID = @DishID;

            SELECT IngredientID, DisplayOrder
            FROM DishIngredients
            WHERE DishID = @DishID
            ORDER BY DisplayOrder ASC;
            """;

        using var multi = await conn.QueryMultipleAsync(sql, new { DishID = dishId });

        var dishData = await multi.ReadSingleOrDefaultAsync<DataDish>();
        if (dishData is null) return null;

        // Dapper mappa direttamente sul record DishIngredient(int IngredientID, int DisplayOrder)
        var ingredients = await multi.ReadAsync<DishIngredient>();

        return DomainDish.Rehydrate(
            dishData.DishID,
            dishData.DishCategoryID,
            dishData.DishName,
            dishData.DishDescription,
            dishData.UnitPrice,
            dishData.IsAvailable,
            ingredients
        );
    }

    public async Task<int> AddAsync(DomainDish dish)
    {
        using IDbConnection conn = connectionFactory.CreateConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            const string insertDishSql = """
                INSERT INTO Dishes (DishCategoryID, DishName, DishDescription, UnitPrice, IsAvailable)
                OUTPUT INSERTED.DishID
                VALUES (@DishCategoryID, @DishName, @DishDescription, @UnitPrice, @IsAvailable);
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
                    INSERT INTO DishIngredients (DishID, IngredientID, DisplayOrder)
                    VALUES (@DishID, @IngredientID, @DisplayOrder);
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

    public async Task UpdateAsync(DomainDish dish)
    {
        using IDbConnection conn = connectionFactory.CreateConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            const string updateDishSql = """
                UPDATE Dishes
                SET DishCategoryID = @DishCategoryID,
                    DishName = @DishName,
                    DishDescription = @DishDescription,
                    UnitPrice = @UnitPrice,
                    IsAvailable = @IsAvailable
                WHERE DishID = @DishID;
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
                "DELETE FROM DishIngredients WHERE DishID = @DishID;",
                new { dish.DishID },
                transaction
            );

            if (dish.Ingredients.Any())
            {
                const string insertIngredientSql = """
                    INSERT INTO DishIngredients (DishID, IngredientID, DisplayOrder)
                    VALUES (@DishID, @IngredientID, @DisplayOrder);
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
        using IDbConnection conn = connectionFactory.CreateConnection();

        // Grazie a ON DELETE CASCADE su FK_DishesIngredients_Dishes, SQL Server elimina in automatico le righe figlie.
        // Se invece il piatto è già presente in OrderLines, SQL Server solleverà una SqlException proteggendo lo storico.
        const string sql = "DELETE FROM Dishes WHERE DishID = @DishID;";
        await conn.ExecuteAsync(sql, new { DishID = dishId });
    }
}
