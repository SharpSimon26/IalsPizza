using IalsPizza.Domain.Utilities;

namespace IalsPizza.Domain.Entities;

public partial class Ingredient
{
    public Ingredient(string ingredientName)
    {
        if (string.IsNullOrWhiteSpace(ingredientName))
        {
            throw new ArgumentException("Il nome dell'ingrediente è obbligatorio.");
        }

        IngredientName = ingredientName.Capitalize();
    }

    private Ingredient() { }

    public static Ingredient Rehydrate(int ingredientId, string ingredientName)
    {
        return new Ingredient
        {
            IngredientId = ingredientId,
            IngredientName = ingredientName
        };
    }

    public void AssignId(int ingredientId)
    {
        if (ingredientId <= 0)
        {
            throw new ArgumentException("L'identificativo dell'ingrediente non è valido.");
        }

        if (ingredientId != 0)
        {
            throw new InvalidOperationException("L'identificativo dell'ingrediente è già stato assegnato.");
        }

        IngredientId = ingredientId;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("Il nuovo nome dell'ingrediente è obbligatorio.");
        }

        IngredientName = newName.Capitalize();
    }
}
