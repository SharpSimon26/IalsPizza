namespace IalsPizza.Infrastructure.Models;

internal sealed record OrderDetailRow(
    int OrderId,
    int TableId,
    string TableCode,
    DateTime OrderDate,
    DateTime? ClosedAt);