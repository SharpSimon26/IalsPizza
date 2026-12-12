namespace IalsPizza.Web.ViewModels.Orders;    
    
public sealed record OrderViewModel(
    int OrderId,
    string TableCode,
    int DishCount,
    DateTime OpenedAt,
    OrderStatus Status);