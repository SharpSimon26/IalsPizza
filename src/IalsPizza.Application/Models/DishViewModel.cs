namespace IalsPizza.Application.Models;

public class DishViewModel
{
    public int DishId { get; set; }
    public string DishName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsAvailable { get; set; }
    public string[] Ingredients { get; set; } = [];
    public string Icon { get; set; } = string.Empty;
}
