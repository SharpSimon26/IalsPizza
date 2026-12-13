namespace IalsPizza.Application.DTOs.Table;

public sealed record CreateTableRequest(
    string TableCode,
    bool IsActive);