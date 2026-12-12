namespace IalsPizza.Web.ViewModels.Orders;

public sealed record OrderLineViewModel(
    int OrderLineId,
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice,
    string? Notes,
    LineStatus Status)
{
    public decimal Total => Quantity * UnitPrice;
}
