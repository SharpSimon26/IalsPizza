using IalsPizza.Domain.Entities;

namespace IalsPizza.Domain.Repositories;

public interface IIngredientRepository
{
    Task<Ingredient?> GetByIdAsync(int ingredientId);
    Task<bool> ExistsByNameAsync(string ingredientName, int? excludeId = null);
    Task<int> AddAsync(Ingredient ingredient);
    Task UpdateAsync(Ingredient ingredient);
    Task DeleteAsync(int ingredientId);
}