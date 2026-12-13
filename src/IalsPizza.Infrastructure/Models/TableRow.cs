namespace IalsPizza.Infrastructure.Models;

internal sealed record TableRow(
    int TableId,
    string TableCode,
    bool IsActive);
