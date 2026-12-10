using Dapper;
using IalsPizza.Application.DTOs.Table;
using IalsPizza.Application.Interfaces.Queries;
using IalsPizza.Infrastructure.Database;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories.Queries;

public class TableQueries : AbstractRepository, ITableQueries
{
    public TableQueries(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

    public async Task<IReadOnlyList<TableDto>> GetTablesAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select TableID, TableCode
            from Tables
            order by TableCode
            """;

        var rows = await conn.QueryAsync<TableDto>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return rows.AsList();
    }
}
