namespace IalsPizza.Application.DTOs.Dish;

public class NewDishDto
{
    public string DishName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsAvailable { get; set; } = true;
    public List<int> Ingredients { get; set; } = [];
}
