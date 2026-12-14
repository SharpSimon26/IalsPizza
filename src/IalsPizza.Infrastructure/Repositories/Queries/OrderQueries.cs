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

                sum(case when ol.OrderLineStatusID = 1 then 1 else 0 end) as PendingCount,
                sum(case when ol.OrderLineStatusID = 2 then 1 else 0 end) as PreparingCount,
                sum(case when ol.OrderLineStatusID = 3 then 1 else 0 end) as ToServeCount,
                sum(case when ol.OrderLineStatusID = 4 then 1 else 0 end) as ServedCount,
                sum(case when ol.OrderLineStatusID = 5 then 1 else 0 end) as CanceledCount,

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
                    PendingCount: order.PendingCount,
                    PreparingCount: order.PreparingCount,
                    ToServeCount: order.ToServeCount,
                    ServedCount: order.ServedCount,
                    CanceledCount: order.CanceledCount,
                    OrderDate: order.OrderDate,
                    ClosedAt: order.ClosedAt
                ))
            .ToList();
    }

    public async Task<OrderDetailDto?> GetOrderDetailsAsync(int orderId, CancellationToken cancellationToken = default)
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
            where o.OrderID = @orderId;

            select
                ol.OrderLineID,
                ol.OrderLineStatusID,
                ols.OrderLineStatusName,
                ol.DishID,
                ol.DishName,
                ol.Quantity,
                ol.UnitPrice,
                ol.OrderLineNotes,
                ol.OrderLineDate
            from OrderLines ol
            inner join
                OrderLineStatuses ols
                on ols.OrderLineStatusID = ol.OrderLineStatusID
            where ol.OrderID = @orderId;
            """;

        using var results = await conn.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new { orderId },
                cancellationToken: cancellationToken));

        var orderData = await results.ReadSingleOrDefaultAsync<OrderDetailRow>();

        if (orderData is null)
        {
            return null;
        }

        var orderLineData = (await results.ReadAsync<OrderDetailLineRow>())
            .AsList();

        var dto = new OrderDetailDto(
                OrderId: orderData.OrderId,
                TableId: orderData.TableId,
                TableCode: orderData.TableCode,
                OrderDate: orderData.OrderDate,
                ClosedAt: orderData.ClosedAt,
                OrderLines: orderLineData.Select(x => new OrderLineDto(
                    OrderLineId: x.OrderLineId,
                    OrderLineStatus: x.OrderLineStatusId,
                    DishId: x.DishId,
                    DishName: x.DishName,
                    Quantity: x.Quantity,
                    UnitPrice: x.UnitPrice,
                    OrderLineNotes: x.OrderLineNotes,
                    OrderLineDate: x.OrderLineDate
                )).ToList());

        return dto;
    }

    public async Task<IReadOnlyList<OrderLineStatisticsDto>> GetOrderStatisticsAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select
                ols.OrderLineStatusID,
                ols.OrderLineStatusName,
                count(ol.OrderLineID) as LineCount
            from OrderLineStatuses ols
            left join OrderLines ol
                on ol.OrderLineStatusID = ols.OrderLineStatusID
            group by
                ols.OrderLineStatusID,
                ols.OrderLineStatusName
            order by
                ols.OrderLineStatusID;
            """;

        var results = (await conn.QueryAsync<OrderLineStatisticsDto>(
            new CommandDefinition(
                sql, 
                cancellationToken: cancellationToken)
        )).AsList();

        return results;
    }
}
