namespace IalsPizza.Domain.Entities;

public class Ingredient
{
    public int IngredientID { get; private set; }
    public string IngredientName { get; private set; } = string.Empty;

    // Costruttore per creare un NUOVO ingrediente
    public Ingredient(string ingredientName)
    {
        if (string.IsNullOrWhiteSpace(ingredientName))
            throw new ArgumentException("Il nome dell'ingrediente è obbligatorio.");

        IngredientName = NormalizeName(ingredientName);
    }

    private Ingredient() { }

    // Ricostruzione dal DB
    public static Ingredient Rehydrate(int ingredientId, string ingredientName)
    {
        return new Ingredient
        {
            IngredientID = ingredientId,
            IngredientName = ingredientName
        };
    }

    // Regola di business per rinominare
    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Il nuovo nome dell'ingrediente è obbligatorio.");

        IngredientName = NormalizeName(newName);
    }

    // Regola di dominio: prima lettera maiuscola (es. "mozzarella" -> "Mozzarella")
    private static string NormalizeName(string name)
    {
        var trimmed = name.Trim();
        return char.ToUpper(trimmed[0]) + trimmed[1..].ToLower();
    }
}
