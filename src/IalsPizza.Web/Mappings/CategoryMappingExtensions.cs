using IalsPizza.Application.DTOs.Category;
using IalsPizza.Web.ViewModels;

namespace IalsPizza.Web.Mappings;

public static class CategoryMappingExtensions
{
    public static CategoryViewModel ToViewModel(this CategoryDto dto)
    {
        return new CategoryViewModel(
            CategoryId: dto.CategoryId,
            CategoryName: dto.CategoryName,
            CategoryIcon: dto.CategoryIcon
        );
    }
}
