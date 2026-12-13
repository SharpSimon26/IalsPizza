namespace IalsPizza.Application.DTOs.Table;

public sealed record UpdateTableRequest(
    int TableId,
    string TableCode,
    bool IsActive);
