namespace IalsPizza.Web.ViewModels;    
    
public sealed record OrderViewModel(
    int OrderId,
    string TableCode,
    int DishCount,
    DateTime OpenedAt,
    OrderStatus Status);