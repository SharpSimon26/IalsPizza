namespace IalsPizza.Application.DTOs.Category;

public sealed record UpdateCategoryRequest(
    int CategoryID, 
    string CategoryName, 
    string? CategoryIcon);
