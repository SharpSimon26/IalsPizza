using IalsPizza.Application.DTOs.Dish;
using IalsPizza.Application.Interfaces.Repositories;
using IalsPizza.Application.Mappings;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;

namespace IalsPizza.Application.Services;

public class DishApplicationService : IDishApplicationService
{
    private readonly IDishRepository _dishRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IIngredientRepository _ingredientRepository;

    public DishApplicationService(IDishRepository dishRepository, ICategoryRepository categoryRepository, IIngredientRepository ingredientRepository)
    {
        _dishRepository = dishRepository;
        _categoryRepository = categoryRepository;
        _ingredientRepository = ingredientRepository;
    }

    public async Task<DishDto?> GetByIdAsync(int dishId, CancellationToken cancellationToken = default)
    {
        var dish = await _dishRepository.GetByIdAsync(dishId, cancellationToken);

        if (dish is null)
        {
            return null;
        }

        return dish.ToDto();
    }

    public async Task<DishDto> CreateAsync(CreateDishRequest request, CancellationToken cancellationToken = default)
    {
        var dish = new Dish(
            dishCategoryId: request.CategoryId, 
            dishName: request.DishName, 
            unitPrice: request.UnitPrice, 
            dishDescription: request.Description,
            isAvailable: request.IsAvailable);

        dish.ReplaceIngredients(request.Ingredients);

        if (await _dishRepository.ExistsByNameAsync(dish.DishName, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Il piatto '{dish.DishName}' esiste già");
        }

        if ((await _categoryRepository.GetByIdAsync(dish.DishCategoryId, cancellationToken: cancellationToken)) == null)
        {
            throw new InvalidOperationException($"La categoria '{dish.DishCategoryId}' non esiste");
        }

        if (!await _ingredientRepository.ExistAllAsync(dish.Ingredients.Select(i => i.IngredientId), cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException("Uno o più ingredienti selezionati non esistono.");
        }

        var dishId = await _dishRepository.AddAsync(dish, cancellationToken);

        dish.AssignId(dishId);

        return dish.ToDto();
    }

    public async Task<DishDto> UpdateAsync(UpdateDishRequest request, CancellationToken cancellationToken = default)
    {
        var dish = await _dishRepository.GetByIdAsync(request.DishId, cancellationToken)
            ?? throw new KeyNotFoundException($"Il piatto con id '{request.DishId}' non esiste");

        dish.UpdateDetails(
            dishCategoryId: request.CategoryId,
            dishName: request.DishName,
            dishDescription: request.Description,
            unitPrice: request.UnitPrice,
            isAvailable: request.IsAvailable);

        dish.ReplaceIngredients(request.Ingredients);

        if (await _dishRepository.ExistsByNameAsync(dish.DishName, dish.DishId, cancellationToken))
        {
            throw new InvalidOperationException($"Esiste già un altro piatto chiamato '{dish.DishName}'.");
        }

        if ((await _categoryRepository.GetByIdAsync(dish.DishCategoryId, cancellationToken: cancellationToken)) == null)
        {
            throw new InvalidOperationException($"La categoria '{dish.DishCategoryId}' non esiste");
        }

        if (!await _ingredientRepository.ExistAllAsync(dish.Ingredients.Select(i => i.IngredientId), cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException("Uno o più ingredienti selezionati non esistono.");
        }

        await _dishRepository.UpdateAsync(dish, cancellationToken: cancellationToken);

        return dish.ToDto();
    }
}
