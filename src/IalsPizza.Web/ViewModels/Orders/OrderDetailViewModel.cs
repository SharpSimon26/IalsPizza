namespace IalsPizza.Web.ViewModels.Orders;

public sealed class OrderDetailViewModel()
{
    public int OrderId { get; set; }
    public int TableId { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? ClosedAt { get; set; }
    public List<OrderLineViewModel> OrderLines { get; set; } = [];
}
