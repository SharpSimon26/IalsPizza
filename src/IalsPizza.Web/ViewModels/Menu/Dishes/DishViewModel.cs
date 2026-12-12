namespace IalsPizza.Web.ViewModels.Menu.Dishes;

public sealed record DishViewModel(
    int DishId, 
    string DishName, 
    string? Description, 
    decimal UnitPrice, 
    bool IsAvailable, 
    List<int> Ingredients, 
    int CategoryId);
