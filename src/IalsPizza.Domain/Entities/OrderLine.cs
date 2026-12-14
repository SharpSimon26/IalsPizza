using IalsPizza.Domain.Shared;

namespace IalsPizza.Domain.Entities;

public partial class OrderLine
{
    public int OrderLineID { get; private set; }
    public int OrderID { get; private set; }
    public OrderLineStatuses OrderLineStatusID { get; private set; }
    public int DishID { get; private set; }
    public string DishName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public string? OrderLineNotes { get; private set; }
    public DateTime OrderLineDate { get; private set; }
}
