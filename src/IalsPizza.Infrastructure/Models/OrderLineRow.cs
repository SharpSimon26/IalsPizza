using IalsPizza.Domain.Shared;

namespace IalsPizza.Infrastructure.Models;

internal sealed record OrderLineRow(
    int OrderLineId,
    int OrderId,
    OrderLineStatuses OrderLineStatusId,
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice,
    string? OrderLineNotes,
    DateTime OrderLineDate);