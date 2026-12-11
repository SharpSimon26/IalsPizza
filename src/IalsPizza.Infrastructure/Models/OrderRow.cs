namespace IalsPizza.Infrastructure.Models;

internal sealed record OrderRow(
    int OrderID, 
    int TableID, 
    DateTime OrderDate, 
    DateTime? ClosedAt);