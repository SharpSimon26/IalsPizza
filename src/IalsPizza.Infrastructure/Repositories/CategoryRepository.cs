using Dapper;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
using System.Data;

namespace IalsPizza.Infrastructure.Repositories;

public class CategoryRepository : AbstractRepository, ICategoryRepository
{
    public CategoryRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<Category?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsByNameAsync(string categoryName, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
