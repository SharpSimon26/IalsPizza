namespace IalsPizza.Infrastructure.Models;

internal sealed record OrderDetailLineRow(
    int OrderLineId,
    int OrderLineStatusId,
    string OrderLineStatusName,
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice,
    string? OrderLineNotes,
    DateTime OrderLineDate);
