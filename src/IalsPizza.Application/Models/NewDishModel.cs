namespace IalsPizza.Application.Models;

public class NewDishModel
{
    public string DishName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsAvailable { get; set; } = true;
    public List<string> Ingredients { get; set; } = [];
}
