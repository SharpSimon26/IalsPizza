namespace IalsPizza.Domain.Entities;

public class PaymentMethod
{
    public int PaymentMethodID { get; private set; }
    public string PaymentMethodName { get; private set; } = string.Empty;
}
