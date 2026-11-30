namespace IalsPizza.Infrastructure.DataModels;

public class Order
{
    public int OrderID { get; set; }
    public int TableID { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime ClosedAt { get; set; }
}
