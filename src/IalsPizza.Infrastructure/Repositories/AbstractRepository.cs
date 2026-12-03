using IalsPizza.Infrastructure.Database;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public abstract class AbstractRepository
{
    protected readonly IDbConnectionFactory connectionFactory;

    protected AbstractRepository(IDbConnectionFactory connectionFactory)
    {
        this.connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    protected Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        return connectionFactory.CreateConnectionAsync(cancellationToken);
    }
}
