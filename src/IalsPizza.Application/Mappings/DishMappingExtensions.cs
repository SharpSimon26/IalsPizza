using IalsPizza.Application.DTOs.Dish;
using IalsPizza.Domain.Entities;

namespace IalsPizza.Application.Mappings;

public static class DishMappingExtensions
{
    public static DishDto ToDto(this Dish dish)
    {
        return new DishDto(
            DishId: dish.DishId, 
            DishName: dish.DishName, 
            Description: dish.DishDescription, 
            UnitPrice: dish.UnitPrice, 
            IsAvailable: dish.IsAvailable, 
            Ingredients: dish.Ingredients.Select(m => m.IngredientId).ToList(), 
            CategoryId: dish.DishCategoryId);
    }

    public static DishDto ToDto(this Dish dish, int dishId)
    {
        return new DishDto(
            DishId: dishId, 
            DishName: dish.DishName, 
            Description: dish.DishDescription, 
            UnitPrice: dish.UnitPrice, 
            IsAvailable: dish.IsAvailable, 
            Ingredients: dish.Ingredients.Select(m => m.IngredientId).ToList(), 
            CategoryId: dish.DishCategoryId);
    }
}
