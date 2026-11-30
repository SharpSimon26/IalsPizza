using System.Data;

namespace IalsPizza.Infrastructure.Database;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}