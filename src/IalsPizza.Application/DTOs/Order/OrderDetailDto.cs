namespace IalsPizza.Application.DTOs.Order;

public sealed record OrderDetailDto(
    int OrderId,
    int TableId,
    DateTime OrderDate,
    DateTime? ClosedAt,
    IReadOnlyList<OrderLineDto> OrderLines);
