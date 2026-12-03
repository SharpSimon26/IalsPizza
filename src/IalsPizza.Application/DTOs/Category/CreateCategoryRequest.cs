namespace IalsPizza.Application.DTOs.Category;

public sealed record CreateCategoryRequest(
    string CategoryName, 
    string? CategoryIcon);
