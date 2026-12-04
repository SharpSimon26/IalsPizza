using Dapper;
using IalsPizza.Application.DTOs.Category;
using IalsPizza.Application.Interfaces.Queries;
using IalsPizza.Infrastructure.Database;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories.Queries;

public class CategoryQueries : AbstractRepository, ICategoryQueries
{
    public CategoryQueries(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select DishCategoryID CategoryID, DishCategoryName CategoryName, DishCategoryIcon CategoryIcon
            from DishCategories
            order by DishCategoryName
            """;

        var rows = await conn.QueryAsync<CategoryDto>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return rows.AsList();
    }
}
