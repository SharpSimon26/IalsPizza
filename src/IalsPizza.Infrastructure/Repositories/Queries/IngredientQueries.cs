using Dapper;
using IalsPizza.Application.DTOs.Ingredient;
using IalsPizza.Application.Interfaces.Queries;
using IalsPizza.Infrastructure.Database;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories.Queries;

public class IngredientQueries : AbstractRepository, IIngredientQueries
{
    public IngredientQueries(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

    public async Task<IReadOnlyList<IngredientDto>> GetIngredientsAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select IngredientID, IngredientName
            from Ingredients
            order by IngredientName
            """;

        var rows = await conn.QueryAsync<IngredientDto>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return rows.AsList();
    }
}
