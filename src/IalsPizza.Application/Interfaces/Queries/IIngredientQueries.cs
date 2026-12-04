using IalsPizza.Application.DTOs.Ingredient;

namespace IalsPizza.Application.Interfaces.Queries;

public interface IIngredientQueries
{
    Task<IReadOnlyList<IngredientDto>> GetIngredientsAsync(CancellationToken cancellationToken = default);
}
