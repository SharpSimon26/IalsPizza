namespace IalsPizza.Domain.Entities;

public partial class Dish
{
    public int DishID { get; private set; }
    public int DishCategoryID { get; private set; }
    public string DishName { get; private set; } = string.Empty;
    public string? DishDescription { get; private set; }
    public decimal UnitPrice { get; private set; }
    public bool IsAvailable { get; private set; }
}
