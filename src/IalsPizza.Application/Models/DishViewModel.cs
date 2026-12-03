namespace IalsPizza.Application.Models;

public record DishViewModel(
    int DishId, 
    string DishName, 
    string Description, 
    decimal UnitPrice, 
    bool IsAvailable, 
    List<int> Ingredients, 
    string Category, 
    string Icon);
