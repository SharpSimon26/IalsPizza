namespace IalsPizza.Application.DTOs.Order;

public sealed record CreateOrderLineRequest(
    int DishId,
    string? OrderLineNotes);