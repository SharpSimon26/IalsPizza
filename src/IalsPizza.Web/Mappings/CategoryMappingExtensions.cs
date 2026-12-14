using IalsPizza.Application.DTOs.Category;
using IalsPizza.Web.ViewModels.Menu.Categories;

namespace IalsPizza.Web.Mappings;

public static class CategoryMappingExtensions
{
    public static CreateCategoryRequest ToCreateRequest(this CategoryFormViewModel viewModel)
    {
        return new CreateCategoryRequest(
            CategoryName: viewModel.CategoryName,
            CategoryIcon: viewModel.CategoryIcon);
    }

    public static UpdateCategoryRequest ToUpdateRequest(this CategoryFormViewModel viewModel)
    {
        return new UpdateCategoryRequest(
            CategoryId: viewModel.CategoryId.GetValueOrDefault(),
            CategoryName: viewModel.CategoryName,
            CategoryIcon: viewModel.CategoryIcon);
    }

    public static CategoryFormViewModel ToFormViewModel(this CategoryViewModel viewModel)
    {
        return new CategoryFormViewModel
        {
            CategoryId = viewModel.CategoryId,
            CategoryName = viewModel.CategoryName,
            CategoryIcon = viewModel.CategoryIcon
        };
    }


    public static CategoryViewModel ToViewModel(this CategoryDto dto)
    {
        return new CategoryViewModel(
            CategoryId: dto.CategoryId,
            CategoryName: dto.CategoryName,
            CategoryIcon: dto.CategoryIcon
        );
    }

    public static List<CategoryViewModel> ToViewModelList(this IEnumerable<CategoryDto> dtos)
    {
        return dtos.Select(dto => dto.ToViewModel())
                   .ToList();
    }
}
