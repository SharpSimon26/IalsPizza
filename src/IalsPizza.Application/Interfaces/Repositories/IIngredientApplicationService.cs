using IalsPizza.Application.DTOs.Ingredient;

namespace IalsPizza.Application.Interfaces.Repositories;

public interface IIngredientApplicationService
{
    Task<IngredientDto?> GetByIdAsync(int ingredientId, CancellationToken cancellationToken = default);
    Task<IngredientDto> CreateAsync(CreateIngredientRequest request, CancellationToken cancellationToken = default);
    Task<IngredientDto> UpdateAsync(UpdateIngredientRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int ingredientId, CancellationToken cancellationToken = default);
}