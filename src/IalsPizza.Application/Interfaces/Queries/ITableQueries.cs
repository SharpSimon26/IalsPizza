using IalsPizza.Application.DTOs.Table;

namespace IalsPizza.Application.Interfaces.Queries;

public interface ITableQueries
{
    Task<IReadOnlyList<TableDto>> GetTablesAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
}
