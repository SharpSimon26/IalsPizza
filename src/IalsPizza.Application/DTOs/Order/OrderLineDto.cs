using IalsPizza.Domain.Shared;

namespace IalsPizza.Application.DTOs.Order;

public sealed record OrderLineDto(
    int OrderLineId,
    OrderLineStatuses OrderLineStatus,
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice,
    string? OrderLineNotes,
    DateTime OrderLineDate);
