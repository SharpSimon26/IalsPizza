using IalsPizza.Application.DTOs.Ingredient;
using IalsPizza.Domain.Entities;

namespace IalsPizza.Application.Mappings;

public static class IngredientMappingExtensions
{
    public static IngredientDto ToDto(this Ingredient ingredient)
    {
        return new IngredientDto(
            ingredient.IngredientId, 
            ingredient.IngredientName);
    }

    public static IngredientDto ToDto(this Ingredient ingredient, int newId)
    {
        return new IngredientDto(
            newId, 
            ingredient.IngredientName);
    }
}
