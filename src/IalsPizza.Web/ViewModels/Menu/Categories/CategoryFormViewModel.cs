namespace IalsPizza.Web.ViewModels.Menu.Categories;

public sealed class CategoryFormViewModel
{
    public int? CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryIcon { get; set; }
}
