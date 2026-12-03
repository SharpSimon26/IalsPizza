namespace IalsPizza.Application.DTOs;

public sealed record CreateCategoryRequest(
    string CategoryName, 
    string? CategoryIcon);
