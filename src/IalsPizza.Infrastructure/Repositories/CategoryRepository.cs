using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public class CategoryRepository : AbstractRepository, ICategoryRepository
{
    public CategoryRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<Category?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select DishCategoryID, DishCategoryName, DishCategoryIcon
            from DishCategories
            where DishCategoryID = @categoryID;
            """;

        var row = await conn.QuerySingleOrDefaultAsync<CategoryRow>(
            new CommandDefinition(
                sql,
                new { categoryID = categoryId },
                cancellationToken: cancellationToken));

        if (row is null)
        {
            return null;
        }

        return Category.Rehydrate(row.DishCategoryID, row.DishCategoryName, row.DishCategoryIcon);
    }

    public async Task<bool> ExistsByNameAsync(string categoryName, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 1
            from DishCategories
            where DishCategoryName = @categoryName
                and (@excludeId is null or DishCategoryID <> @excludeId);
            """;

        var exists = await conn.ExecuteScalarAsync<int?>(
            new CommandDefinition(
                sql,
                new { categoryName = categoryName, excludeId = excludeId },
                cancellationToken: cancellationToken));

        return exists.HasValue;
    }

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);
        const string sql = """
            insert into DishCategories (DishCategoryName, DishCategoryIcon)
            output inserted.DishCategoryID
            values (@categoryName)
            """;

        var newId = await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sql,
                new { categoryName = category.CategoryName, categoryIcon = category.CategoryIcon },
                cancellationToken: cancellationToken));

        category.AssignId(newId);
    }

    public async Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);
        const string sql = """
            update DishCategories
            set DishCategoryName = @CategoryName, DishCategoryIcon = @CategoryIcon
            where DishCategoryID = @CategoryID
            """;

        await conn.ExecuteAsync(
            new CommandDefinition(
                sql,
                new { CategoryName = category.CategoryName, CategoryIcon = category.CategoryIcon, CategoryID = category.CategoryID },
                cancellationToken: cancellationToken
        ));
    }

    public async Task DeleteAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);
        const string sql = "delete from DishCategories where DishCategoryID = @categoryId;";

        await conn.ExecuteAsync(
            new CommandDefinition(
                sql,
                new { categoryId = categoryId },
                cancellationToken: cancellationToken
            ));
    }

    private sealed record CategoryRow(int DishCategoryID, string DishCategoryName, string? DishCategoryIcon);
}
