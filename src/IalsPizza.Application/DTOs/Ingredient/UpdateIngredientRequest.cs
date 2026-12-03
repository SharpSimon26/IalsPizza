namespace IalsPizza.Application.DTOs.Ingredient;

public sealed record UpdateIngredientRequest(
    int IngredientID, 
    string IngredientName);
