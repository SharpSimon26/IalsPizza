using IalsPizza.Application.DTOs.Ingredient;
using IalsPizza.Web.ViewModels;

namespace IalsPizza.Web.Mappings;

public static class IngredientMappingExtensions
{
    public static IngredientViewModel ToViewModel(this IngredientDto dto)
    {
        return new IngredientViewModel(
            IngredientId: dto.IngredientId,
            IngredientName: dto.IngredientName);
    }
}
