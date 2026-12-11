namespace IalsPizza.Application.DTOs.Order;

public sealed record OrderLineDto(
    int OrderLineId,
    int OrderLineStatusId,
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice,
    string? OrderLineNotes,
    DateTime OrderLineDate);
