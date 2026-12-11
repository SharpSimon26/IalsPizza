namespace IalsPizza.Domain.Entities;

public partial class OrderLineStatus
{
    private OrderLineStatus() { }

    public static OrderLineStatus Rehydrate(int orderLineStatusId, string orderLineStatusName)
    {
        return new OrderLineStatus
        {
            OrderLineStatusID = orderLineStatusId,
            OrderLineStatusName = orderLineStatusName
        };
    }
}
