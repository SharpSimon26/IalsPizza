namespace IalsPizza.Domain.Entities;

public partial class Order
{
    private readonly List<OrderLine> _orderLines = [];
    public IReadOnlyList<OrderLine> OrderLines => _orderLines.AsReadOnly();

    public Order(int tableId, DateTime orderDate, DateTime? closedAt)
    {
        ValidateDetails(tableId, orderDate, closedAt);

        TableID = tableId;
        OrderDate = orderDate;
        ClosedAt = closedAt;
    }

    private Order() { }

    public void AssignId(int orderId)
    {
        if (orderId <= 0)
        {
            throw new ArgumentException("L'identificativo dell'ordine non è valido.");
        }

        if (OrderID > 0)
        {
            throw new InvalidOperationException("L'identificativo dell'ordine è già stato assegnato.");
        }

        OrderID = orderId;

        foreach (var orderLine in _orderLines)
        {
            orderLine.AssignOrderId(orderId);
        }
    }

    public void AddOrderLine(
        int orderLineStatusId,
        int dishId,
        string dishName,
        int quantity,
        decimal unitPrice,
        string? orderLineNotes,
        DateTime orderLineDate)
    {
        if (ClosedAt is not null)
        {
            throw new InvalidOperationException("Non è possibile aggiungere piatti a un ordine chiuso.");
        }

        _orderLines.Add(new OrderLine(
            orderLineStatusId,
            dishId,
            dishName,
            quantity,
            unitPrice,
            orderLineNotes,
            orderLineDate));
    }

    public void RemoveOrderLine(int orderLineId)
    {
        var orderLine = _orderLines.FirstOrDefault(i => i.OrderLineID == orderLineId)
            ?? throw new InvalidOperationException("La riga d'ordine non è presente in questo ordine.");

        _orderLines.Remove(orderLine);
    }

    public static Order Rehydrate(
        int orderId, 
        int tableId, 
        DateTime orderDate, 
        DateTime? closedAt, 
        IEnumerable<OrderLine>? orderLines = null)
    {
        var order = new Order
        {
            OrderID = orderId,
            TableID = tableId,
            OrderDate = orderDate,
            ClosedAt = closedAt
        };

        if (orderLines is not null)
        {
            order._orderLines.AddRange(orderLines);
        }

        return order;
    }

    private static void ValidateDetails(int tableId, DateTime orderDate, DateTime? closedAt)
    {
        if (tableId <= 0)
        {
            throw new ArgumentException("Il tavolo selezionato non è valido.");
        }

        if (orderDate > DateTime.Now.AddSeconds(30))
        {
            throw new ArgumentException("La data dell'ordine non può essere collocata nel futuro.");
        }

        if (closedAt != null && closedAt > DateTime.Now.AddSeconds(30))
        {
            throw new ArgumentException("La data di chiusura dell'ordine non può essere collocata nel futuro.");
        }

        if (closedAt != null && closedAt < orderDate)
        {
            throw new ArgumentException("La data di chiusura non può precedere la data dell'ordine.");
        }
    }
}
