namespace IalsPizza.Infrastructure.DataModels;

public class Payment
{
    public int PaymentID { get; set; }
    public int OrderID { get; set; }
    public int PaymentMethodID { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal AmountPaid { get; set; }
}
