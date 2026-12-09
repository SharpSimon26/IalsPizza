namespace IalsPizza.Application.DTOs.Ingredient;

public sealed record UpdateIngredientRequest(
    int IngredientId, 
    string IngredientName);
