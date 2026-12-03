using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Application.DTOs.Ingredient;
using IalsPizza.Application.Interfaces;

namespace IalsPizza.Application.Services;

public class IngredientApplicationService : IIngredientApplicationService
{
    public async Task<IngredientDto?> GetByIdAsync(int ingredientId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<IngredientDto> CreateAsync(CreateIngredientRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<IngredientDto> UpdateAsync(UpdateIngredientRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteAsync(int ingredientId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
