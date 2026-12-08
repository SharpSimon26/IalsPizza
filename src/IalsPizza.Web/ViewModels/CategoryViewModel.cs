namespace IalsPizza.Web.ViewModels;

public sealed record CategoryViewModel(
    int CategoryId,
    string CategoryName,
    string? CategoryIcon);