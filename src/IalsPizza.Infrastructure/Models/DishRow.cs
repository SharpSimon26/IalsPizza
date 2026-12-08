namespace IalsPizza.Infrastructure.Models;

internal sealed record DishRow(
    int DishId,
    string DishName,
    string Description,
    decimal UnitPrice,
    bool IsAvailable,
    int CategoryId);
