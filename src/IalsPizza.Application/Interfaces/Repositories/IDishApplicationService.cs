using IalsPizza.Application.DTOs.Dish;

namespace IalsPizza.Application.Interfaces.Repositories;

public interface IDishApplicationService
{
    Task<DishDto?> GetByIdAsync(int dishId, CancellationToken cancellationToken);
    Task<DishDto> CreateAsync(CreateDishRequest request, CancellationToken cancellationToken = default);
    Task<DishDto> UpdateAsync(UpdateDishRequest request, CancellationToken cancellationToken = default);

}