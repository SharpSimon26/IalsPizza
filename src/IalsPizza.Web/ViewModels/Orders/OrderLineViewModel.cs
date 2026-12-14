using IalsPizza.Domain.Shared;

namespace IalsPizza.Web.ViewModels.Orders;

public sealed record OrderLineViewModel(
    int OrderLineId,
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice,
    string? Notes,
    OrderLineStatuses Status)
{
    public decimal Total => Quantity * UnitPrice;
}
