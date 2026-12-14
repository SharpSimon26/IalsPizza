using Dapper;
using IalsPizza.Application.DTOs.Table;
using IalsPizza.Application.Interfaces.Queries;
using IalsPizza.Infrastructure.Database;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories.Queries;

public class TableQueries : AbstractRepository, ITableQueries
{
    public TableQueries(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

    public async Task<IReadOnlyList<TableDto>> GetTablesAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        // Query su tavoli ed eventuali ordini aperti associati
        const string sql = """
            select 
                t.TableID, 
                t.TableCode,
                t.IsActive,
                o.OrderID,
                count(ol.OrderLineID) DishCount,
                o.OrderDate OpenedAt,
                o.ClosedAt
            from Tables t
            left join Orders o
                on o.TableID = t.TableID
            left join OrderLines ol
                on ol.OrderID = o.OrderID
            where (@activeOnly = 0 or t.IsActive = 1)
            group by
                t.TableID,
                t.TableCode,
                t.IsActive,
                o.OrderID,
                o.OrderDate,
                o.ClosedAt
            having o.ClosedAt is NULL
            order by t.TableCode
            """;

        var results = await conn.QueryAsync<TableDto>(
            new CommandDefinition(
                sql,
                new { activeOnly },
                cancellationToken: cancellationToken));

        return results.AsList();
    }
}
