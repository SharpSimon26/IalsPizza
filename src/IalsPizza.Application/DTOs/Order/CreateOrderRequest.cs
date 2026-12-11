namespace IalsPizza.Application.DTOs.Order;

public sealed class CreateOrderRequest
{
    public int TableId { get; init; }

    public List<CreateOrderLineRequest> OrderLines { get; init; } = [];
}
