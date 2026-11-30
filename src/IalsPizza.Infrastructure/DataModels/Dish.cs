namespace IalsPizza.Infrastructure.DataModels;

public class Dish
{
    public int DishID { get; set; }
    public int DishCategoryID { get; set; }
    public string DishName { get; set; } = string.Empty;
    public string DishDescription { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsAvailable { get; set; }
}