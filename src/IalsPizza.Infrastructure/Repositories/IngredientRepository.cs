using System.Data;
using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Infrastructure.Database;

namespace IalsPizza.Infrastructure.Repositories;

public class IngredientRepository : AbstractRepository, IIngredientRepository
{
    public IngredientRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<IEnumerable<Ingredient>> GetAllAsync()
    {
        using IDbConnection db = connectionFactory.CreateConnection();
        var sql = "select * from Ingredients order by IngredientName";
        var ingredients = await db.QueryAsync<Ingredient>(sql);

        return ingredients;
    }

    public async Task<Ingredient?> GetByNameAsync(string ingredientName)
    {
        using IDbConnection db = connectionFactory.CreateConnection();
        var sql = "select * from Ingredients where IngredientName = @ingredientName";
        var ingredient = await db.QueryFirstOrDefaultAsync<Ingredient>(sql, new { ingredientName });

        return ingredient;
    }
}
