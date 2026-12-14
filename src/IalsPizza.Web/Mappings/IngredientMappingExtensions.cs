using IalsPizza.Application.DTOs.Ingredient;
using IalsPizza.Web.ViewModels.Menu.Ingredients;

namespace IalsPizza.Web.Mappings;

public static class IngredientMappingExtensions
{
    public static CreateIngredientRequest ToCreateRequest(this IngredientFormViewModel viewModel)
    {
        return new CreateIngredientRequest(
            IngredientName: viewModel.IngredientName);
    }

    public static UpdateIngredientRequest ToUpdateRequest(this IngredientFormViewModel viewModel)
    {
        return new UpdateIngredientRequest(
            IngredientId: viewModel.IngredientId.GetValueOrDefault(), 
            IngredientName: viewModel.IngredientName);
    }

    public static IngredientFormViewModel ToFormViewModel(this IngredientViewModel viewModel)
    {
        return new IngredientFormViewModel
        {
            IngredientId = viewModel.IngredientId,
            IngredientName = viewModel.IngredientName
        };
    }

    public static IngredientViewModel ToViewModel(this IngredientDto dto)
    {
        return new IngredientViewModel(
            IngredientId: dto.IngredientId,
            IngredientName: dto.IngredientName);
    }

    public static List<IngredientViewModel> ToViewModelList(this IEnumerable<IngredientDto> dtos)
    {
        return dtos.Select(dto => dto.ToViewModel())
                   .ToList();
    }
}
