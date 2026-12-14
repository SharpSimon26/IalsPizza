using IalsPizza.Domain.Shared;

namespace IalsPizza.Domain.Entities;

public partial class OrderLine
{
    public OrderLine(
        OrderLineStatuses orderLineStatus,
        int dishId,
        string dishName,
        int quantity,
        decimal unitPrice,
        string? orderLineNotes,
        DateTime orderLineDate)
    {
        ValidateDetails(
            orderLineStatus,
            dishId,
            dishName,
            quantity,
            unitPrice,
            orderLineDate);

        OrderLineStatusID = orderLineStatus;
        DishID = dishId;
        DishName = dishName.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
        OrderLineNotes = orderLineNotes?.Trim();
        OrderLineDate = orderLineDate;
    }

    private OrderLine() { }

    public static OrderLine Rehydrate(
        int orderLineId,
        int orderId, 
        OrderLineStatuses orderLineStatus, 
        int dishId, 
        string dishName, 
        int quantity, 
        decimal unitPrice,
        string? orderLineNotes, 
        DateTime orderLineDate)
    {
        return new OrderLine
        {
            OrderLineID = orderLineId,
            OrderID = orderId,
            OrderLineStatusID = orderLineStatus,
            DishID = dishId,
            DishName = dishName,
            Quantity = quantity,
            UnitPrice = unitPrice,
            OrderLineNotes = orderLineNotes,
            OrderLineDate = orderLineDate
        };
    }

    private static void ValidateDetails(
        OrderLineStatuses orderLineStatus,
        int dishId,
        string dishName,
        int quantity,
        decimal unitPrice,
        DateTime orderLineDate)
    {
        if (orderLineStatus <= 0)
        {
            throw new ArgumentException("Lo stato della riga d'ordine non è valido.");
        }

        if (dishId <= 0)
        {
            throw new ArgumentException("Il piatto selezionato non è valido.");
        }

        if (string.IsNullOrWhiteSpace(dishName))
        {
            throw new ArgumentException("Il nome del piatto è obbligatorio.");
        }

        if (quantity <= 0)
        {
            throw new ArgumentException("La quantità deve essere maggiore di zero.");
        }

        if (unitPrice < 0)
        {
            throw new ArgumentException("Il prezzo unitario non può essere negativo.");
        }

        if (orderLineDate > DateTime.Now.AddSeconds(30))
        {
            throw new ArgumentException("La data della riga d'ordine non può essere collocata nel futuro.");
        }
    }

    internal void AssignOrderId(int orderId)
    {
        if (orderId <= 0)
        {
            throw new ArgumentException("L'identificativo dell'ordine non è valido.");
        }

        if (OrderID > 0)
        {
            throw new InvalidOperationException("La riga d'ordine è già associata a un altro ordine.");
        }

        OrderID = orderId;
    }

    public void ChangeStatus(OrderLineStatuses newOrderLineStatus)
    {
        var currentStatus = OrderLineStatusID;

        switch ((currentStatus, newOrderLineStatus))
        {
            case (OrderLineStatuses.Pending, OrderLineStatuses.Preparing or OrderLineStatuses.ToServe or OrderLineStatuses.Canceled):
            case (OrderLineStatuses.Preparing, OrderLineStatuses.ToServe or OrderLineStatuses.Canceled):
            case (OrderLineStatuses.ToServe, OrderLineStatuses.Served or OrderLineStatuses.Canceled):
                OrderLineStatusID = newOrderLineStatus;
                break;

            default:
                throw new InvalidOperationException("La transizione di stato richiesta non è consentita.");
        }   
    }
}
