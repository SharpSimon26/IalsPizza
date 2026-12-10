namespace IalsPizza.Application.DTOs.Category;

public sealed record CategoryDto(
    int CategoryId, 
    string CategoryName, 
    string? CategoryIcon,
    int DishCount = 0);
