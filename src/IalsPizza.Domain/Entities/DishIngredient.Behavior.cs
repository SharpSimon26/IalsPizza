namespace IalsPizza.Domain.Entities;

public partial class DishIngredient
{
    public DishIngredient(int ingredientId, int displayOrder)
    {
        if (ingredientId <= 0)
        {
            throw new ArgumentException("L' ID dell'ingrediente è obbligatorio.");
        }

        if (displayOrder <= 0)
        {
            throw new ArgumentException("Display Order è obbligatorio.");
        }

        IngredientID = ingredientId;
        ChangeDisplayOrder(displayOrder);
    }

    private DishIngredient() { }

    public static DishIngredient Rehydrate(int dishId, int ingredientId, int displayOrder)
    {
        return new DishIngredient
        {
            DishID = dishId,
            IngredientID = ingredientId,
            DisplayOrder = displayOrder
        };
    }

    public void AssignId(int id)
    {
        if (DishID <= 0)
        {
            throw new InvalidOperationException("L'ID è già stato assegnato.");
        }

        if (id <= 0)
        {
            throw new ArgumentException("ID non valido.");
        }

        DishID = id;
    }

    public void ChangeDisplayOrder(int displayOrder)
    {
        DisplayOrder = displayOrder;
    }
}