namespace IalsPizza.Application.DTOs.Category;

public sealed record UpdateCategoryRequest(
    int CategoryId, 
    string CategoryName, 
    string? CategoryIcon);
