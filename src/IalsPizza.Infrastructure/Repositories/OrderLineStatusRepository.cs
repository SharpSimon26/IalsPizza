using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
using IalsPizza.Infrastructure.Models;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public class OrderLineStatusRepository : AbstractRepository, IOrderLineStatusRepository
{
    public OrderLineStatusRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<OrderLineStatus?> GetByNameAsync(string statusName, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await connectionFactory.CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 
                OrderLineStatusID, OrderLineStatusName
            from 
                OrderLineStatuses
            where 
                OrderLineStatusName = @statusName;
            """;

        var status = await conn.QuerySingleOrDefaultAsync<OrderLineStatusRow>(
            new CommandDefinition(
                sql,
                new { statusName },
                cancellationToken: cancellationToken));

        return status is null
            ? null
            : OrderLineStatus.Rehydrate(
                status.OrderLineStatusID,
                status.OrderLineStatusName);
    }
}
