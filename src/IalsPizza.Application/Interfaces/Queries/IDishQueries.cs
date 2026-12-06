using IalsPizza.Application.DTOs.Dish;

namespace IalsPizza.Application.Interfaces.Queries;

public interface IDishQueries
{
    Task<IReadOnlyList<DishDto>> GetDishesAsync(CancellationToken cancellationToken = default);
}
