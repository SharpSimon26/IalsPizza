using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Application.DTOs.Category;
using IalsPizza.Application.Interfaces.Repositories;
using IalsPizza.Application.Mappings;

namespace IalsPizza.Application.Services;

public class CategoryApplicationService : ICategoryApplicationService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IDishRepository _dishRepository;

    public CategoryApplicationService(ICategoryRepository categoryRepository, IDishRepository dishRepository)
    {
        _categoryRepository = categoryRepository;
        _dishRepository = dishRepository;
    }

    public async Task<CategoryDto?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);

        if (category is null)
        {
            return null;
        }

        return category.ToDto();
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = new Category(
            categoryName: request.CategoryName,
            categoryIcon: request.CategoryIcon);

        if (await _categoryRepository.ExistsByNameAsync(category.CategoryName, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"La categoria '{category.CategoryName}' esiste già.");
        }

        int categoryId = await _categoryRepository.AddAsync(category, cancellationToken);

        category.AssignId(categoryId);

        return category.ToDto();
    }

    public async Task<CategoryDto> UpdateAsync(UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken)
                       ?? throw new KeyNotFoundException("Categoria non trovata.");

        category.Rename(request.CategoryName);
        category.ChangeIcon(request.CategoryIcon);

        if (await _categoryRepository.ExistsByNameAsync(category.CategoryName, excludeId: category.CategoryId, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Esiste già un'altra categoria chiamata '{category.CategoryName}'.");
        }

        await _categoryRepository.UpdateAsync(category, cancellationToken);

        return category.ToDto();
    }

    public async Task DeleteAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken) 
            ?? throw new KeyNotFoundException("Categoria non trovata");

        if (await _dishRepository.IsCategoryUsedAsync(categoryId, cancellationToken))
        {
            throw new InvalidOperationException(
                $"Impossibile cancellare la categoria '{category.CategoryName}'");
        }

        await _categoryRepository.DeleteAsync(categoryId, cancellationToken);
    }
}
