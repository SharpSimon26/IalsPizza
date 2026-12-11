namespace IalsPizza.Domain.Entities;

public partial class OrderLineStatus
{
    public int OrderLineStatusID { get; private set; }
    public string OrderLineStatusName { get; private set; } = string.Empty;
}
