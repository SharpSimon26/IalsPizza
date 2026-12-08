namespace IalsPizza.Application.DTOs.Dish;

public record DishDto(
    int DishId, 
    string DishName, 
    string? Description, 
    decimal UnitPrice, 
    bool IsAvailable, 
    IReadOnlyList<int> Ingredients, 
    int CategoryId);
