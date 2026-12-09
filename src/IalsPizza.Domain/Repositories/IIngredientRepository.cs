using IalsPizza.Domain.Entities;

namespace IalsPizza.Domain.Repositories;

public interface IIngredientRepository
{
    Task<Ingredient?> GetByIdAsync(int ingredientId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string ingredientName, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistAllAsync(IEnumerable<int> ingredientIds, CancellationToken cancellationToken = default);
    Task<int> AddAsync(Ingredient ingredient, CancellationToken cancellationToken = default);
    Task UpdateAsync(Ingredient ingredient, CancellationToken cancellationToken = default);
    Task DeleteAsync(int ingredientId, CancellationToken cancellationToken = default);
}