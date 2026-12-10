using IalsPizza.Application.DTOs.Table;

namespace IalsPizza.Application.Interfaces.Repositories;

public interface ITableApplicationService
{
    Task<TableDto?> GetByIdAsync(int tableId, CancellationToken cancellationToken = default);
    Task<TableDto> CreateAsync(CreateTableRequest request, CancellationToken cancellationToken = default);
    Task<TableDto> UpdateAsync(UpdateTableRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int tableId, CancellationToken cancellationToken = default);
}
