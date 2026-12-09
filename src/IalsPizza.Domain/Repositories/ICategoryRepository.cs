using IalsPizza.Domain.Entities;

namespace IalsPizza.Domain.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string categoryName, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<int> AddAsync(Category category, CancellationToken cancellationToken = default);
    Task UpdateAsync(Category category, CancellationToken cancellationToken = default);
    Task DeleteAsync(int categoryId, CancellationToken cancellationToken = default);
}
