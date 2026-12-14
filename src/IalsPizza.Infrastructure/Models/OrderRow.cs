namespace IalsPizza.Infrastructure.Models;

internal sealed record OrderRow(
    int OrderID, 
    int TableID,
    string TableCode,
    int DishCount,
    int PendingCount,
    int PreparingCount,
    int ToServeCount,
    int ServedCount,
    int CanceledCount,
    DateTime OrderDate, 
    DateTime? ClosedAt);