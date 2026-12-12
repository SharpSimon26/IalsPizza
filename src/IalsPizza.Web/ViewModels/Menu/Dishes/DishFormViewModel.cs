namespace IalsPizza.Web.ViewModels.Menu.Dishes;

public sealed class DishFormViewModel
{
    public int? DishId { get; set; }
    public string DishName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? UnitPrice { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int CategoryId { get; set; }
    public List<int> Ingredients { get; set; } = [];
};
