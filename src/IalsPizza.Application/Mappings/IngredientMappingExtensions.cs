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
}
