namespace IalsPizza.Application.DTOs.Table;

public sealed record TableDto(
    int TableId,
    string TableCode,
    int? OrderId = null,
    int DishCount = 0,
    DateTime? OpenedAt = null,
    DateTime? ClosedAt = null);