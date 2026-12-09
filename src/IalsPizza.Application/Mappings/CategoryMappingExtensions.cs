using IalsPizza.Application.DTOs.Category;
using IalsPizza.Domain.Entities;

namespace IalsPizza.Application.Mappings;

public static class CategoryMappingExtensions
{
    public static CategoryDto ToDto(this Category category)
    {
        return new CategoryDto(
            CategoryId: category.CategoryId, 
            CategoryName: category.CategoryName, 
            CategoryIcon: category.CategoryIcon);
    }

    public static CategoryDto ToDto(this Category category, int newId)
    {
        return new CategoryDto(
            CategoryId: newId, 
            CategoryName: category.CategoryName, 
            CategoryIcon: category.CategoryIcon);
    }
}
