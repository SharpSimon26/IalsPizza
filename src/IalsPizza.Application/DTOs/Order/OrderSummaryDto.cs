namespace IalsPizza.Application.DTOs.Order;

public sealed record OrderSummaryDto(
    int OrderId, 
    int TableId,
    string TableCode,
    int DishCount,
    DateTime OrderDate,
    DateTime? ClosedAt);
