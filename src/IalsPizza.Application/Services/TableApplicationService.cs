using IalsPizza.Domain.Entities;
using IalsPizza.Application.DTOs.Table;
using IalsPizza.Application.Interfaces.Repositories;
using IalsPizza.Application.Mappings;
using IalsPizza.Domain.Repositories;

namespace IalsPizza.Application.Services;

public class TableApplicationService : ITableApplicationService
{
    private readonly ITableRepository _tableRepository;

    public TableApplicationService(ITableRepository tableRepository)
    {
        _tableRepository = tableRepository;
    }

    public async Task<TableDto?> GetByIdAsync(int tableId, CancellationToken cancellationToken = default)
    {
        var table = await _tableRepository.GetByIdAsync(tableId, cancellationToken);

        if (table == null)
        {
            return null;
        }

        return table.ToDto();
    }

    public async Task<TableDto> CreateAsync(CreateTableRequest request, CancellationToken cancellationToken = default)
    {
        var table = new Table(
                tableCode: request.TableCode);

        if (await _tableRepository.ExistsByNameAsync(table.TableCode, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Il tavolo '{table.TableCode}' esiste già.");
        }

        int tableId = await _tableRepository.AddAsync(table, cancellationToken);

        table.AssignId(tableId);

        return table.ToDto();
    }

    public async Task<TableDto> UpdateAsync(UpdateTableRequest request, CancellationToken cancellationToken = default)
    {
        var table = await _tableRepository.GetByIdAsync(request.TableId, cancellationToken)
                    ?? throw new KeyNotFoundException($"Tavolo '{request.TableId}' non trovato.");

        table.Rename(request.TableCode);

        if (await _tableRepository.ExistsByNameAsync(table.TableCode, excludeId: table.TableId, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Esiste già un altro tavolo con codice '{table.TableCode}'.");
        }

        await _tableRepository.UpdateAsync(table, cancellationToken);

        return table.ToDto();
    }

    public async Task DeleteAsync(int tableId, CancellationToken cancellationToken = default)
    {
        var table = await _tableRepository.GetByIdAsync(tableId, cancellationToken)
                    ?? throw new KeyNotFoundException($"Tavolo '{tableId}' non trovato.");

        // TODO: Verifica che non ci siano ordini attivi prima di cancellare il tavolo

        await _tableRepository.DeleteAsync(tableId, cancellationToken);
    }
}
