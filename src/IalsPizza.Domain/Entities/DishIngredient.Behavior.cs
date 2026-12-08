namespace IalsPizza.Domain.Entities;

public partial class DishIngredient
{
    public DishIngredient(int ingredientId, int displayOrder)
    {
        if (ingredientId <= 0)
        {
            throw new ArgumentException("L'ID dell'ingrediente non è valido.");
        }

        if (displayOrder <= 0)
        {
            throw new ArgumentException("Display Order è obbligatorio.");
        }

        IngredientId = ingredientId;
        ChangeDisplayOrder(displayOrder);
    }

    private DishIngredient() { }

    public static DishIngredient Rehydrate(int dishId, int ingredientId, int displayOrder)
    {
        if (dishId <= 0)
        {
            throw new ArgumentException("L'ID del piatto non è valido.");
        }

        return new DishIngredient
        {
            DishId = dishId,
            IngredientId = ingredientId,
            DisplayOrder = displayOrder
        };
    }

    /*
    public void AssignId(int id)
    {
        if (DishId > 0)
        {
            throw new InvalidOperationException("L'ID è già stato assegnato.");
        }

        if (id <= 0)
        {
            throw new ArgumentException("ID non valido.");
        }

        DishId = id;
    }
    */

    public void ChangeDisplayOrder(int displayOrder)
    {
        if (displayOrder <= 0)
        {
            throw new ArgumentException("L'ordine di visualizzazione deve essere maggiore di zero.");
        }

        DisplayOrder = displayOrder;
    }
}