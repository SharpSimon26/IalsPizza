namespace IalsPizza.Application.DTOs;

public sealed record UpdateCategoryRequest(
    int CategoryID, 
    string CategoryName, 
    string? CategoryIcon);
