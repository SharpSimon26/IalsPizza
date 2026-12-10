namespace IalsPizza.Domain.Entities;

public partial class Order
{
    public int OrderID { get; private set; }
    public int TableID { get; private set; }
    public DateTime OrderDate { get; private set; }
    public DateTime? ClosedAt { get; private set; }
}
