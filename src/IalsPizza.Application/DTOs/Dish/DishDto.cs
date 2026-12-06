namespace IalsPizza.Application.DTOs.Dish;

public record DishDto(
    int DishId, 
    string DishName, 
    string Description, 
    decimal UnitPrice, 
    bool IsAvailable, 
    List<int> Ingredients, 
    int CategoryId,
    string Icon);
