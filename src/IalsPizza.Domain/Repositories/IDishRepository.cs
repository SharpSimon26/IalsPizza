using IalsPizza.Domain.Entities;

namespace IalsPizza.Domain.Repositories;

public interface IDishRepository
{
    Task<Dish?> GetByIdAsync(int dishId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string dishName, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> IsCategoryUsedAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<bool> IsIngredientUsedAsync(int ingredientId, CancellationToken cancellationToken = default);
    Task<int> AddAsync(Dish dish, CancellationToken cancellationToken = default);
    Task UpdateAsync(Dish dish, CancellationToken cancellationToken = default);
    Task DeleteAsync(int dishId, CancellationToken cancellationToken = default);
}
