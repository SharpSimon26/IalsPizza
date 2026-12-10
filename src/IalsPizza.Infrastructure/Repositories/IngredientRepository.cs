using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
using IalsPizza.Infrastructure.Models;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public class IngredientRepository : AbstractRepository, IIngredientRepository
{
    public IngredientRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<Ingredient?> GetByIdAsync(int ingredientId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 
                IngredientID, 
                IngredientName
            from 
                Ingredients
            where 
                IngredientID = @IngredientID;
            """;

        var row = await conn.QuerySingleOrDefaultAsync<IngredientRow>(
            new CommandDefinition(
                sql, 
                new { IngredientID = ingredientId },
                cancellationToken: cancellationToken));

        if (row is null)
        {
            return null;
        }

        return Ingredient.Rehydrate(row.IngredientID, row.IngredientName);
    }

    public async Task<bool> ExistsByNameAsync(string ingredientName, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 1
            from 
                Ingredients
            where 
                IngredientName = @ingredientName
                and (@excludeId is null or IngredientID <> @excludeId);
            """;

        var exists = await conn.ExecuteScalarAsync<int?>(
            new CommandDefinition(
                sql, 
                new { ingredientName = ingredientName, excludeId = excludeId },
                cancellationToken: cancellationToken));

        return exists.HasValue;
    }

    public async Task<bool> ExistAllAsync(IEnumerable<int> ingredientIds, CancellationToken cancellationToken = default)
    {
        var ids = ingredientIds.Distinct().ToArray();

        if (ids.Length == 0)
        {
            return true;
        }

        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 
                count(*)
            from 
                Ingredients
            where 
                IngredientID in @IngredientIds;
            """;

        var count = await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sql,
                new { IngredientIds = ids },
                cancellationToken: cancellationToken));

        return count == ids.Length;
    }

    public async Task<int> AddAsync(Ingredient ingredient, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            insert into 
                Ingredients (IngredientName)
            output 
                inserted.IngredientID
            values 
                (@IngredientName)
            """;

        var newId = await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sql,
                new { ingredient.IngredientName },
                cancellationToken: cancellationToken));
        
        return newId;
    }

    public async Task UpdateAsync(Ingredient ingredient, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            update 
                Ingredients
            set 
                IngredientName = @IngredientName
            where 
                IngredientID = @IngredientId
            """;

        await conn.ExecuteAsync(
            new CommandDefinition(
                sql,
                new { ingredient.IngredientName, ingredient.IngredientId },
                cancellationToken: cancellationToken
        ));
    }

    public async Task DeleteAsync(int ingredientId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = "delete from Ingredients where IngredientID = @ingredientId;";

        await conn.ExecuteAsync(
            new CommandDefinition(
                sql,
                new { ingredientId = ingredientId },
                cancellationToken: cancellationToken
            ));
    }
}
