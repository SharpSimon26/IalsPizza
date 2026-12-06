namespace IalsPizza.Web.ViewModels;

public sealed record OrderLineViewModel(
    int OrderLineId,
    string DishName,
    int Quantity,
    decimal UnitPrice,
    string? Notes,
    LineStatus Status)
{
    public decimal Total => Quantity * UnitPrice;
}
