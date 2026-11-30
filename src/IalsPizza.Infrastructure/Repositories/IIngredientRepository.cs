using IalsPizza.Domain.Entities;

namespace IalsPizza.Infrastructure.Repositories;

public interface IIngredientRepository
{
    Task<IEnumerable<Ingredient>> GetAllAsync();
    Task<Ingredient?> GetByNameAsync(string ingredientName);
}
