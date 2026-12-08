using Dapper;
using IalsPizza.Application.DTOs.Dish;
using IalsPizza.Application.Interfaces.Queries;
using IalsPizza.Infrastructure.Database;
using IalsPizza.Infrastructure.Models;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories.Queries;

public class DishQueries : AbstractRepository, IDishQueries
{
    public DishQueries(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

    public async Task<IReadOnlyList<DishDto>> GetDishesAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 
                DishID DishId,
                DishName,
                DishDescription Description,
                UnitPrice,
                IsAvailable,
                DishCategoryID CategoryID
            from Dishes
            order by DishName

            select
                DishId,
                IngredientId,
                DisplayOrder
            from DishIngredients
            order by DishID, DisplayOrder, IngredientID;
            """;

        using var results = await conn.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        var dishes = (await results.ReadAsync<DishRow>())
            .AsList();

        var ingredients = (await results.ReadAsync<DishIngredientRow>())
            .AsList();

        var ingredientsByDish = ingredients
            .GroupBy(x => x.DishId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<int>)group
                    .Select(x => x.IngredientId)
                    .ToList());

        return dishes
            .Select(dish => new DishDto(
                DishId: dish.DishId,
                DishName: dish.DishName,
                Description: dish.Description,
                UnitPrice: dish.UnitPrice,
                IsAvailable: dish.IsAvailable,
                Ingredients: ingredientsByDish.GetValueOrDefault(dish.DishId, []),
                CategoryId: dish.CategoryId))
            .ToList();
    }
}
