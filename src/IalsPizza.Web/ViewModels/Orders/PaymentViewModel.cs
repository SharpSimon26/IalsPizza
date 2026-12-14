namespace IalsPizza.Web.ViewModels.Orders;

public sealed record PaymentViewModel(
    string Method,
    decimal Amount,
    DateTime Time,
    string Icon);
