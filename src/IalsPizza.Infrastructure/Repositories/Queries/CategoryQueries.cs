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
            select 
                DishCategoryID CategoryID, 
                DishCategoryName CategoryName, 
                DishCategoryIcon CategoryIcon,
                0 as DishCount
            from DishCategories
            order by DishCategoryName
            """;

        var rows = await conn.QueryAsync<CategoryDto>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesWithDishCountAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 
                c.DishCategoryID CategoryID, 
            	c.DishCategoryName CategoryName, 
            	c.DishCategoryIcon CategoryIcon,
            	count(d.DishID) DishCount
            from DishCategories c
            inner join Dishes d
            	on  c.DishCategoryID = d.DishCategoryID
            group by
            	c.DishCategoryID,
            	c.DishCategoryName,
            	c.DishCategoryIcon
            order by c.DishCategoryName
            """;

        var rows = await conn.QueryAsync<CategoryDto>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return rows.AsList();
    }
}
