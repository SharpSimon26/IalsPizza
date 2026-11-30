using IalsPizza.Domain.Entities;

namespace IalsPizza.Infrastructure.Repositories;

public interface IDishCategoryRepository
{
    Task<IEnumerable<DishCategory>> GetAllAsync();
    Task<DishCategory?> GetByNameAsync(string dishCategoryName);
}
