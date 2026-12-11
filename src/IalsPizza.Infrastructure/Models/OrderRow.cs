namespace IalsPizza.Infrastructure.Models;

internal sealed record OrderRow(
    int OrderID, 
    int TableID,
    string TableCode,
    int DishCount,
    DateTime OrderDate, 
    DateTime? ClosedAt);