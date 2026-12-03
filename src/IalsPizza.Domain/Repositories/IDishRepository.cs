using IalsPizza.Domain.Entities;

namespace IalsPizza.Domain.Repositories;

public interface IDishRepository
{
    Task<Dish?> GetByIdAsync(int dishId);
    Task<int> AddAsync(Dish dish);
    Task UpdateAsync(Dish dish);
    Task DeleteAsync(int dishId);
}
