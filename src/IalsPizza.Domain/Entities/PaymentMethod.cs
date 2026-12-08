namespace IalsPizza.Domain.Entities;

public partial class PaymentMethod
{
    public int PaymentMethodId { get; private set; }
    public string PaymentMethodName { get; private set; } = string.Empty;
}
