namespace IalsPizza.Infrastructure.Models;

internal sealed record DishIngredientRow(
    int DishId,
    int IngredientId,
    int DisplayOrder);
