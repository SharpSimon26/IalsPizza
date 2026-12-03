namespace IalsPizza.Application.DTOs;

public sealed record CategoryDto(
    int CategoryID, 
    string CategoryName, 
    string? CategoryIcon);
