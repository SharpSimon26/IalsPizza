namespace IalsPizza.Application.DTOs.Order;

public sealed record OrderDto(
    int orderId, 
    int tableId, 
    DateTime orderDate,
    DateTime? closedDate);