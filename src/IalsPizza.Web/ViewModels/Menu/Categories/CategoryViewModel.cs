namespace IalsPizza.Web.ViewModels.Menu.Categories;

public sealed record CategoryViewModel(
    int CategoryId,
    string CategoryName,
    string? CategoryIcon);