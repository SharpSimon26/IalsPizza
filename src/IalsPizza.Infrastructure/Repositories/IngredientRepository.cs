using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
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
            select IngredientID, IngredientName
            from Ingredients
            where IngredientID = @IngredientID;
            """;

        // Mappa il risultato SQL sul record privato (non su Ingredient!)
        var row = await conn.QuerySingleOrDefaultAsync<IngredientRow>(
            new CommandDefinition(
                sql, 
                new { IngredientID = ingredientId },
                cancellationToken: cancellationToken));

        // Se non esiste sul DB, restituisce null
        if (row is null)
        {
            return null;
        }

        // Ricostruisce l'entità di Dominio usando Rehydrate
        return Ingredient.Rehydrate(row.IngredientID, row.IngredientName);
    }

    public async Task<bool> ExistsByNameAsync(string ingredientName, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 1
            from Ingredients
            where IngredientName = @ingredientName
                and (@excludeId is null or IngredientID <> @excludeId);
            """;

        var exists = await conn.ExecuteScalarAsync<int?>(
            new CommandDefinition(
                sql, 
                new { ingredientName = ingredientName, excludeId = excludeId },
                cancellationToken: cancellationToken));

        return exists.HasValue;
    }

    public async Task AddAsync(Ingredient ingredient, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);
        const string sql = """
            insert into Ingredients (IngredientName)
            output inserted.IngredientID
            values (@IngredientName)
            """;

        var newId = await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sql,
                new { ingredient.IngredientName },
                cancellationToken: cancellationToken));
        
        ingredient.AssignId(newId);
    }

    public async Task UpdateAsync(Ingredient ingredient, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);
        const string sql = """
            update Ingredients
            set IngredientName = @IngredientName
            where IngredientID = @IngredientID
            """;

        await conn.ExecuteAsync(
            new CommandDefinition(
                sql,
                new { ingredient.IngredientName, ingredient.IngredientID },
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

    // Record privato visibile SOLO dentro questo repository.
    // I nomi dei parametri coincidono esattamente con le colonne della SELECT.
    private sealed record IngredientRow(int IngredientID, string IngredientName);
}
