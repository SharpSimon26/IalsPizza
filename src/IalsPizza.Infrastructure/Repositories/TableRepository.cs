using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
using IalsPizza.Infrastructure.Models;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public class TableRepository : AbstractRepository, ITableRepository
{
    public TableRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<Table?> GetByIdAsync(int tableId, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select
                TableID,
                TableCode
            from
                Tables
            where
                TableID = @TableID
            """;

        var row = await conn.QuerySingleOrDefaultAsync<TableRow>(
            new CommandDefinition(
                sql,
                new { TableID = tableId },
                cancellationToken: cancellationToken));

        if (row is null)
        {
            return null;
        }

        return Table.Rehydrate(row.TableId, row.TableCode);
    }

    public async Task<bool> ExistsByNameAsync(string tableCode, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select 1
            from
                Tables
            where
                TableCode = @tableCode
                and (@excludeId is null or TableID <> @excludeId);
            """;

        var exists = await conn.ExecuteScalarAsync<int?>(
            new CommandDefinition(
                sql,
                new { tableCode = tableCode, excludeId = excludeId },
                cancellationToken: cancellationToken));

        return exists.HasValue;
    }

    public async Task<int> AddAsync(Table table, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            insert into 
                Tables (TableCode)
            output 
                inserted.TableID
            values 
                (@TableCode)
            """;

        var newId = await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(
                sql,
                new { table.TableCode },
                cancellationToken: cancellationToken));

        return newId;
    }

    public async Task UpdateAsync(Table table, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            update
                Tables
            set
                TableCode = @TableCode
            where
                TableID = @TableId
            """;

        await conn.ExecuteAsync(
            new CommandDefinition(
                sql,
                new { table.TableCode, table.TableId },
                cancellationToken: cancellationToken
            ));
    }

    public async Task DeleteAsync(int tableId, CancellationToken cancellationToken)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = "delete from Tables where TableID = @tableId;";

        await conn.ExecuteAsync(
            new CommandDefinition(
                sql,
                new { tableId = tableId },
                cancellationToken: cancellationToken
            ));
    }
}
