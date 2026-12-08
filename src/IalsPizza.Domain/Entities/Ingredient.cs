namespace IalsPizza.Domain.Entities;

public partial class Ingredient
{
    public int IngredientId { get; private set; }
    public string IngredientName { get; private set; } = string.Empty;
}
