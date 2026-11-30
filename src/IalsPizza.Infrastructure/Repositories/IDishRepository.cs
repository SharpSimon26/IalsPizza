using DomainDish = IalsPizza.Domain.Entities.Dish;

namespace IalsPizza.Infrastructure.Repositories;

public interface IDishRepository
{
    Task<DomainDish?> GetByIdAsync(int dishId);
    Task<int> AddAsync(DomainDish dish);
    Task UpdateAsync(DomainDish dish);
    Task DeleteAsync(int dishId);
}
