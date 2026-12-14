using IalsPizza.Application.DTOs.Dish;
using IalsPizza.Web.ViewModels.Menu.Dishes;

namespace IalsPizza.Web.Mappings;

public static class DishMappingExtensions
{
    public static CreateDishRequest ToCreateRequest(this DishFormViewModel viewModel)
    {
        return new CreateDishRequest
        {
            DishName = viewModel.DishName,
            Description = viewModel.Description,
            CategoryId = viewModel.CategoryId,
            UnitPrice = viewModel.UnitPrice.GetValueOrDefault(),
            IsAvailable = viewModel.IsAvailable,
            Ingredients = viewModel.Ingredients
        };
    }

    public static UpdateDishRequest ToUpdateRequest(this DishFormViewModel viewModel)
    {
        return new UpdateDishRequest
        {
            DishId = viewModel.DishId.GetValueOrDefault(),
            DishName = viewModel.DishName,
            Description = viewModel.Description,
            CategoryId = viewModel.CategoryId,
            UnitPrice = viewModel.UnitPrice.GetValueOrDefault(),
            IsAvailable = viewModel.IsAvailable,
            Ingredients = viewModel.Ingredients
        };
    }

    public static DishFormViewModel ToFormViewModel(this DishViewModel viewModel)
    {
        return new DishFormViewModel
        {
            DishId = viewModel.DishId,
            DishName = viewModel.DishName,
            Description = viewModel.Description,
            CategoryId = viewModel.CategoryId,
            UnitPrice = viewModel.UnitPrice,
            IsAvailable = viewModel.IsAvailable,
            Ingredients = viewModel.Ingredients
        };
    }

    public static DishViewModel ToViewModel(this DishDto dto)
    {
        return new DishViewModel(
            DishId: dto.DishId,
            DishName: dto.DishName,
            Description: dto.Description,
            UnitPrice: dto.UnitPrice,
            IsAvailable: dto.IsAvailable,
            Ingredients: dto.Ingredients.ToList(),
            CategoryId: dto.CategoryId);
    }

    public static List<DishViewModel> ToViewModelList(this IEnumerable<DishDto> dtos)
    {
        return dtos.Select(dto => dto.ToViewModel())
                   .ToList();
    }
}
