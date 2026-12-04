using IalsPizza.Application.DTOs.Category;

namespace IalsPizza.Application.Interfaces.Queries;

public interface ICategoryQueries
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);

}
