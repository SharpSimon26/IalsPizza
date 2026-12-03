using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Application.DTOs;
using IalsPizza.Application.Interfaces;

namespace IalsPizza.Application.Services;

public class CategoryApplicationService : ICategoryApplicationService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryApplicationService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryDto?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);

        if (category is null)
        {
            return null;
        }

        return MapToDto(category);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        // 1. Istanzia l'entità di dominio (esegue Capitalize e validazioni base)
        var category = new Category(request.CategoryName, request.CategoryIcon);

        // 2. Controllo applicativo di unicità sul nome già normalizzato
        if (await _categoryRepository.ExistsByNameAsync(category.CategoryName, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"La categoria '{category.CategoryName}' esiste già.");
        }

        // 3. Salva su DB e assegna l'ID generato all'entità
        await _categoryRepository.AddAsync(category, cancellationToken);

        // 4. Restituisce il DTO a Blazor
        return MapToDto(category);
    }

    public async Task<CategoryDto> UpdateAsync(UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        // 1. Carica l'entità dal repository
        var category = await _categoryRepository.GetByIdAsync(request.CategoryID, cancellationToken)
                       ?? throw new KeyNotFoundException("Categoria non trovata.");

        // 2. Applica le modifiche tramite i metodi di business del Dominio
        category.Rename(request.CategoryName);
        category.ChangeIcon(request.CategoryIcon);

        // 3. Verifica unicità escludendo la categoria stessa
        if (await _categoryRepository.ExistsByNameAsync(category.CategoryName, excludeId: category.CategoryID, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Esiste già un'altra categoria chiamata '{category.CategoryName}'.");
        }

        // 4. Persiste le modifiche
        await _categoryRepository.UpdateAsync(category, cancellationToken);

        return MapToDto(category);
    }

    public async Task DeleteAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        await _categoryRepository.DeleteAsync(categoryId, cancellationToken);
    }

    private static CategoryDto MapToDto(Category category)
    {
        return new CategoryDto(category.CategoryID, category.CategoryName, category.CategoryIcon);
    }
}
