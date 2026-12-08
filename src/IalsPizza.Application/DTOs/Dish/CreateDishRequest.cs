namespace IalsPizza.Application.DTOs.Dish;

public class CreateDishRequest
{
    public required string DishName { get; set; }
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsAvailable { get; set; } = true;
    public List<int> Ingredients { get; set; } = [];
}
