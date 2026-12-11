using Dapper;
using IalsPizza.Application.DTOs.Order;
using IalsPizza.Application.Interfaces.Queries;
using IalsPizza.Infrastructure.Database;
using IalsPizza.Infrastructure.Models;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories.Queries;

public class OrderQueries : AbstractRepository, IOrderQueries
{
    public OrderQueries(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<IReadOnlyList<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select
                o.OrderID,
                o.TableID,
                t.TableCode,
                o.OrderDate,
                o.ClosedAt
            from Orders o
            inner join 
                Tables t
                on t.TableID = o.TableID
            order by o.OrderDate
            """;

        var orderRows = await conn.QueryAsync<OrderRow>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return orderRows
            .Select(order => new OrderDto(
                    OrderId: order.OrderID,
                    TableId: order.TableID,
                    OrderDate: order.OrderDate,
                    ClosedAt: order.ClosedAt,
                    OrderLines: []
                ))
            .ToList();
    }

    public async Task<IReadOnlyList<OrderWithStatusDto>> GetOrdersWithStatusAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
