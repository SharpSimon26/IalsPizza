using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Application.DTOs.Ingredient;
using IalsPizza.Application.Interfaces.Repositories;
using IalsPizza.Application.Mappings;

namespace IalsPizza.Application.Services;

public class IngredientApplicationService : IIngredientApplicationService
{
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IDishRepository _dishRepository;

    public IngredientApplicationService(IIngredientRepository ingredientRepository, IDishRepository dishRepository)
    {
        _ingredientRepository = ingredientRepository;
        _dishRepository = dishRepository;
    }

    public async Task<IngredientDto?> GetByIdAsync(int ingredientId, CancellationToken cancellationToken = default)
    {
        var ingredient = await _ingredientRepository.GetByIdAsync(ingredientId, cancellationToken);

        if (ingredient is null)
        {
            return null;
        }

        return ingredient.ToDto();
    }

    public async Task<IngredientDto> CreateAsync(CreateIngredientRequest request, CancellationToken cancellationToken = default)
    {
        var ingredient = new Ingredient(request.IngredientName);

        if (await _ingredientRepository.ExistsByNameAsync(ingredient.IngredientName, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"L'ingrediente' '{ingredient.IngredientName}' esiste già.");
        }

        var ingredientId = await _ingredientRepository.AddAsync(ingredient, cancellationToken);

        ingredient.AssignId(ingredientId);

        return ingredient.ToDto();
    }

    public async Task<IngredientDto> UpdateAsync(UpdateIngredientRequest request, CancellationToken cancellationToken = default)
    {
        var ingredient = await _ingredientRepository.GetByIdAsync(request.IngredientId, cancellationToken)
                       ?? throw new KeyNotFoundException("Ingrediente non trovato.");

        ingredient.Rename(request.IngredientName);

        if (await _ingredientRepository.ExistsByNameAsync(ingredient.IngredientName, excludeId: ingredient.IngredientId, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Esiste già un altro ingrediente chiamato '{ingredient.IngredientName}'.");
        }

        await _ingredientRepository.UpdateAsync(ingredient, cancellationToken);

        return ingredient.ToDto();
    }

    public async Task DeleteAsync(int ingredientId, CancellationToken cancellationToken = default)
    {
        var ingredient = await _ingredientRepository.GetByIdAsync(ingredientId, cancellationToken)
            ?? throw new KeyNotFoundException("Ingrediente non trovato.");

        if (await _dishRepository.IsIngredientUsedAsync(ingredientId, cancellationToken))
        {
            throw new InvalidOperationException(
                $"Impossibile eliminare l'ingrediente '{ingredient.IngredientName}': è utilizzato da uno o più piatti.");
        }

        await _ingredientRepository.DeleteAsync(ingredientId, cancellationToken);
    }
}
