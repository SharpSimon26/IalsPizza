namespace IalsPizza.Infrastructure.DataModels;

public class OrderLine
{
    public int OrderLineID { get; set; }
    public int OrderID { get; set; }
    public int OrderLineStatusID { get; set; }
    public int DishID { get; set; }
    public string DishName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string OrderLineNotes { get; set; } = string.Empty;
    public DateTime OrderLineDate { get; set; }
}
