namespace IalsPizza.Web.ViewModels;

public sealed record PaymentViewModel(
    string Method,
    decimal Amount,
    string Time,
    string Icon);
