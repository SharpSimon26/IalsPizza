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

    public async Task<IReadOnlyList<OrderSummaryDto>> GetOrdersSummaryAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select
                o.OrderID,
                o.TableID,
                t.TableCode,
                count(*) as DishCount,
                o.OrderDate,
                o.ClosedAt
            from Orders o
            inner join 
                Tables t
                on t.TableID = o.TableID
            inner join
                OrderLines ol
                on ol.OrderID = o.OrderID
            group by o.OrderID, 
                     o.TableID, 
                     t.TableCode, 
                     o.OrderDate, 
                     o.ClosedAt
            order by o.OrderDate
            """;

        var orderRows = await conn.QueryAsync<OrderRow>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return orderRows
            .Select(order => new OrderSummaryDto(
                    OrderId: order.OrderID,
                    TableId: order.TableID,
                    TableCode: order.TableCode,
                    DishCount: order.DishCount,
                    OrderDate: order.OrderDate,
                    ClosedAt: order.ClosedAt
                ))
            .ToList();
    }

    public async Task<OrderDetailDto?> GetOrderDetailsAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
