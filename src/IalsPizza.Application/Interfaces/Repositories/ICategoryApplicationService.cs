using IalsPizza.Application.DTOs.Category;

namespace IalsPizza.Application.Interfaces.Repositories;

public interface ICategoryApplicationService
{
    Task<CategoryDto?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<CategoryDto> UpdateAsync(UpdateCategoryRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int categoryId, CancellationToken cancellationToken = default);
}
