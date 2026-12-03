namespace IalsPizza.Application.DTOs.Category;

public sealed record CategoryDto(
    int CategoryID, 
    string CategoryName, 
    string? CategoryIcon);
