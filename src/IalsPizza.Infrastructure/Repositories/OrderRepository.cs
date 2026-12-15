using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Domain.Shared;
using IalsPizza.Infrastructure.Database;
using IalsPizza.Infrastructure.Models;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public class OrderRepository : AbstractRepository, IOrderRepository
{
    public OrderRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);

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
            having o.OrderID = @orderId;

            select
                OrderLineID,
                OrderID,
                OrderLineStatusID,
                DishID,
                DishName,
                Quantity,
                UnitPrice,
                OrderLineNotes,
                OrderLineDate
            from 
                OrderLines
            where
                OrderID = @orderId
            order by
                OrderLineDate
            """;

        using var results = await conn.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new { orderId },
                cancellationToken: cancellationToken));

        var orderData = await results.ReadSingleOrDefaultAsync<OrderRow>();

        if (orderData is null)
        {
            return null;
        }

        var orderLineData = await results.ReadAsync<OrderLineRow>();

        var order = Order.Rehydrate(
            orderData.OrderID, 
            orderData.TableID, 
            orderData.OrderDate,
            orderData.ClosedAt,
            orderLineData.Select(i => 
                OrderLine.Rehydrate(
                    i.OrderLineId, 
                    orderData.OrderID,
                    i.OrderLineStatusId, 
                    i.DishId, 
                    i.DishName, 
                    i.Quantity,
                    i.UnitPrice,
                    i.OrderLineNotes, 
                    i.OrderLineDate))
        );

        return order;
    }

    public async Task<bool> HasOpenOrderForTableAsync(int tableId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);

        const string sql = """
            select cast(
                case when exists (
                    select 1
                    from Orders
                    where TableID = @tableId
                    and ClosedAt is null
                )
                then 1 else 0 end
            as bit);
            """;

        return await conn.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new { tableId },
                cancellationToken: cancellationToken));
    }

    public async Task<int> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var transaction = conn.BeginTransaction();

        try
        {
            const string insertOrderSql = """
                insert into
                    Orders (
                        TableID,
                        OrderDate,
                        ClosedAt
                    )
                    output
                        INSERTED.OrderID
                    values (
                        @TableID,
                        @OrderDate,
                        @ClosedAt
                    );
                """;

            var newOrderId = await conn.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    insertOrderSql,
                    new
                    {
                        order.TableID,
                        order.OrderDate,
                        order.ClosedAt
                    },
                    transaction,
                    cancellationToken: cancellationToken));

            if (order.OrderLines.Count > 0)
            {
                const string insertOrderLineSql = """
                    insert into
                        OrderLines (
                            OrderID,
                            OrderLineStatusID,
                            DishID,
                            DishName,
                            Quantity,
                            UnitPrice,
                            OrderLineNotes,
                            OrderLineDate
                        )
                        values (
                            @OrderID,
                            @OrderLineStatusID,
                            @DishID,
                            @DishName,
                            @Quantity,
                            @UnitPrice,
                            @OrderLineNotes,
                            @OrderLineDate
                        );
                    """;

                var orderLineRows = order.OrderLines.Select(i => new
                {
                    OrderID = newOrderId,
                    i.OrderLineStatusID,
                    i.DishID,
                    i.DishName,
                    i.Quantity,
                    i.UnitPrice,
                    i.OrderLineNotes,
                    i.OrderLineDate
                });

                await conn.ExecuteAsync(
                    new CommandDefinition(
                        insertOrderLineSql,
                        orderLineRows,
                        transaction,
                        cancellationToken: cancellationToken));
            }

            transaction.Commit();

            order.AssignId(newOrderId);

            return newOrderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> TryUpdateOrderLineStatusAsync(int orderId, int orderLineId, OrderLineStatuses expectedStatus, OrderLineStatuses newStatus, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);

        const string sql = """
            update OrderLines
                set OrderLineStatusID = @newStatus
            where OrderLineID = @orderLineId
                and OrderID = @orderId
                and OrderLineStatusID = @expectedStatus
                and exists (
                    select 1
                        from Orders
                    where Orders.OrderID = OrderLines.OrderID
                        and Orders.ClosedAt is null
                );
            """;

        var affectedRows = await conn.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    orderId,
                    orderLineId,
                    expectedStatus = (int)expectedStatus,
                    newStatus = (int)newStatus
                },
                cancellationToken: cancellationToken));

        return affectedRows == 1;
    }

    public async Task DeleteAsync(int orderId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
