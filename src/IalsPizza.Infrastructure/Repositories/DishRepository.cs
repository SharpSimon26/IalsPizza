using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
using IalsPizza.Infrastructure.Models;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public class DishRepository : AbstractRepository, IDishRepository
{
    public DishRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<Dish?> GetByIdAsync(int dishId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 
                DishID DishId, 
                DishName,
                DishDescription Description, 
                UnitPrice,
                IsAvailable,
                DishCategoryID CategoryId
            from 
                Dishes
            where 
                DishID = @DishId;

            select 
                DishID,
                IngredientID IngredientId, 
                DisplayOrder
            from 
                DishIngredients
            where 
                DishID = @DishId
            order by 
                DisplayOrder;
            """;

        using var multi = await conn.QueryMultipleAsync(
            new CommandDefinition(
                sql, 
                new { DishId = dishId }, 
                cancellationToken: cancellationToken));

        var dishData = await multi.ReadSingleOrDefaultAsync<DishRow>();

        if (dishData is null)
        {
            return null;
        }

        var ingredients = await multi.ReadAsync<DishIngredientRow>();

        var dish = Dish.Rehydrate(
            dishData.DishId,
            dishData.CategoryId,
            dishData.DishName,
            dishData.Description,
            dishData.UnitPrice,
            dishData.IsAvailable,
            ingredients.Select(i =>
                DishIngredient.Rehydrate(
                    dishData.DishId,
                    i.IngredientId,
                    i.DisplayOrder))
        );

        return dish;
    }

    public async Task<bool> ExistsByNameAsync(string dishName, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 1
            from Dishes
            where DishName = @dishName
                and (@excludeId is null or DishID <> @excludeId);
            """;

        var exists = await conn.ExecuteScalarAsync<int?>(
            new CommandDefinition(
                sql,
                new { dishName = dishName, excludeId = excludeId },
                cancellationToken: cancellationToken));

        return exists.HasValue;
    }

    public async Task<bool> IsCategoryUsedAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);

        const string sql = """
            select case
                when exists (
                    select *
                    from Dishes
                    where DishCategoryID = @CategoryId
                )
                then 1
                else 0
            end;
            """;

        return await conn.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new { CategoryId = categoryId },
                cancellationToken: cancellationToken));
    }

    public async Task<bool> IsIngredientUsedAsync(int ingredientId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);

        const string sql = """
            select case
                when exists (
                    select 1
                    from DishIngredients
                    where IngredientID = @IngredientId
                )
                then 1
                else 0
            end;
            """;

        return await conn.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new { IngredientId = ingredientId },
                cancellationToken: cancellationToken));
    }

    public async Task<int> AddAsync(Dish dish, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var transaction = conn.BeginTransaction();

        try
        {
            const string insertDishSql = """
                insert into 
                    Dishes (
                        DishCategoryID, 
                        DishName, 
                        DishDescription, 
                        UnitPrice, 
                        IsAvailable
                    )
                    output 
                        INSERTED.DishID
                    values (
                        @DishCategoryId, 
                        @DishName, 
                        @DishDescription, 
                        @UnitPrice, 
                        @IsAvailable
                    );
                """;

            var newDishId = await conn.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    insertDishSql,
                    new
                    {
                        dish.DishCategoryId,
                        dish.DishName,
                        dish.DishDescription,
                        dish.UnitPrice,
                        dish.IsAvailable
                    },
                    transaction,
                    cancellationToken: cancellationToken
                )
            );

            if (dish.Ingredients.Count > 0)
            {
                const string insertIngredientSql = """
                    insert into 
                        DishIngredients (
                            DishID, 
                            IngredientID, 
                            DisplayOrder
                        )
                        values (
                            @DishId, 
                            @IngredientId, 
                            @DisplayOrder
                        );
                    """;

                var ingredientRows = dish.Ingredients.Select(i => new
                {
                    DishID = newDishId,
                    i.IngredientId,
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

    public async Task UpdateAsync(Dish dish, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var transaction = conn.BeginTransaction();

        try
        {
            const string updateDishSql = """
                update 
                    Dishes
                set 
                    DishCategoryID = @DishCategoryId,
                    DishName = @DishName,
                    DishDescription = @DishDescription,
                    UnitPrice = @UnitPrice,
                    IsAvailable = @IsAvailable
                where 
                    DishID = @DishId;
                """;

            var affectedRows = await conn.ExecuteAsync(
                new CommandDefinition(
                    updateDishSql,
                    new
                    {
                        dish.DishId,
                        dish.DishCategoryId,
                        dish.DishName,
                        dish.DishDescription,
                        dish.UnitPrice,
                        dish.IsAvailable
                    },
                    transaction,
                    cancellationToken: cancellationToken));

            if (affectedRows != 1)
            {
                throw new InvalidOperationException(
                    $"Impossibile aggiornare il piatto con ID {dish.DishId}.");
            }

            // Sincronizzo gli ingredienti: elimino le vecchie associazioni e reinserisco lo stato attuale dell'entità
            await conn.ExecuteAsync(
                new CommandDefinition(
                    "delete from DishIngredients where DishID = @DishId;",
                    new { dish.DishId },
                    transaction, 
                    cancellationToken: cancellationToken)
            );

            if (dish.Ingredients.Count > 0)
            {
                const string insertIngredientSql = """
                    insert into 
                        DishIngredients (
                            DishID, 
                            IngredientID, 
                            DisplayOrder
                        )
                        values (
                            @DishId, 
                            @IngredientId, 
                            @DisplayOrder
                        );
                    """;

                var ingredientRows = dish.Ingredients.Select(i => new
                {
                    dish.DishId,
                    i.IngredientId,
                    i.DisplayOrder
                });

                await conn.ExecuteAsync(
                    new CommandDefinition(
                        insertIngredientSql, 
                        ingredientRows, 
                        transaction, 
                        cancellationToken: cancellationToken));
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(int dishId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);

        // Grazie a ON DELETE CASCADE su FK_DishesIngredients_Dishes, SQL Server elimina in automatico le righe figlie.
        // Se invece il piatto è già presente in OrderLines, SQL Server solleverà una SqlException proteggendo lo storico.
        const string sql = "delete from Dishes where DishID = @dishId;";
        await conn.ExecuteAsync(
            new CommandDefinition(
                sql, 
                new { dishId = dishId }, 
                cancellationToken: cancellationToken));
    }
}
