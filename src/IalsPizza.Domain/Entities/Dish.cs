namespace IalsPizza.Domain.Entities;

public partial class Dish
{
    public int DishId { get; private set; }
    public int DishCategoryId { get; private set; }
    public string DishName { get; private set; } = string.Empty;
    public string? DishDescription { get; private set; }
    public decimal UnitPrice { get; private set; }
    public bool IsAvailable { get; private set; }
}
