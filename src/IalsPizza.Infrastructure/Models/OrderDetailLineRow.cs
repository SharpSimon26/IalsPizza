using IalsPizza.Domain.Shared;

namespace IalsPizza.Infrastructure.Models;

internal sealed record OrderDetailLineRow(
    int OrderLineId,
    OrderLineStatuses OrderLineStatusId,
    string OrderLineStatusName,
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice,
    string? OrderLineNotes,
    DateTime OrderLineDate);
