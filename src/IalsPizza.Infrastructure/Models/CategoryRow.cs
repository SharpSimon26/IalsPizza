namespace IalsPizza.Infrastructure.Models;

internal sealed record CategoryRow(
    int DishCategoryID, 
    string DishCategoryName, 
    string? DishCategoryIcon);
