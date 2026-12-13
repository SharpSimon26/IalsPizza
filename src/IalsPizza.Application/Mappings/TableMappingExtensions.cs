using IalsPizza.Application.DTOs.Table;
using IalsPizza.Domain.Entities;

namespace IalsPizza.Application.Mappings;

public static class TableMappingExtensions
{
    public static TableDto ToDto(this Table table)
    {
        return new TableDto(
            TableId: table.TableId,
            TableCode: table.TableCode,
            IsActive: table.IsActive);
    }
}
