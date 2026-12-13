namespace IalsPizza.Web.ViewModels.Orders;

public sealed record OrderLineStatisticsViewModel(
    int OrderLineStatusId,
    string OrderLineStatusName,
    int LineCount);
