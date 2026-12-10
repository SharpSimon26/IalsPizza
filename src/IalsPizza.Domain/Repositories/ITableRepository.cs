using IalsPizza.Domain.Entities;

namespace IalsPizza.Domain.Repositories;

public interface ITableRepository
{
    Task<Table?> GetByIdAsync(int tableId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string tableCode, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<int> AddAsync(Table table, CancellationToken cancellationToken = default);
    Task UpdateAsync(Table table, CancellationToken cancellationToken = default);
    Task DeleteAsync(int tableId, CancellationToken cancellationToken);
}
