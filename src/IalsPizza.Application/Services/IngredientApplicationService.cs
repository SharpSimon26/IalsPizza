using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Application.DTOs.Ingredient;
using IalsPizza.Application.Interfaces.Repositories;

namespace IalsPizza.Application.Services;

public class IngredientApplicationService : IIngredientApplicationService
{
    private readonly IIngredientRepository _ingredientRepository;

    public IngredientApplicationService(IIngredientRepository ingredientRepository)
    {
        _ingredientRepository = ingredientRepository;
    }

    public async Task<IngredientDto?> GetByIdAsync(int ingredientId, CancellationToken cancellationToken = default)
    {
        var ingredient = await _ingredientRepository.GetByIdAsync(ingredientId, cancellationToken);

        if (ingredient is null)
        {
            return null;
        }

        return MapToDto(ingredient);
    }

    public async Task<IngredientDto> CreateAsync(CreateIngredientRequest request, CancellationToken cancellationToken = default)
    {
        var ingredient = new Ingredient(request.IngredientName);

        if (await _ingredientRepository.ExistsByNameAsync(ingredient.IngredientName, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"L'ingrediente' '{ingredient.IngredientName}' esiste già.");
        }

        await _ingredientRepository.AddAsync(ingredient, cancellationToken);

        return MapToDto(ingredient);
    }

    public async Task<IngredientDto> UpdateAsync(UpdateIngredientRequest request, CancellationToken cancellationToken = default)
    {
        var ingredient = await _ingredientRepository.GetByIdAsync(request.IngredientID, cancellationToken)
                       ?? throw new KeyNotFoundException("Ingrediente non trovato.");

        ingredient.Rename(request.IngredientName);

        if (await _ingredientRepository.ExistsByNameAsync(ingredient.IngredientName, excludeId: ingredient.IngredientId, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Esiste già un altro ingrediente chiamato '{ingredient.IngredientName}'.");
        }

        await _ingredientRepository.UpdateAsync(ingredient, cancellationToken);

        return MapToDto(ingredient);
    }

    public async Task DeleteAsync(int ingredientId, CancellationToken cancellationToken = default)
    {
        await _ingredientRepository.DeleteAsync(ingredientId, cancellationToken);
    }

    private static IngredientDto MapToDto(Ingredient ingredient)
    {
        return new IngredientDto(ingredient.IngredientId, ingredient.IngredientName);
    }
}
