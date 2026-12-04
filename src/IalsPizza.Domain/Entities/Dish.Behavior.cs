namespace IalsPizza.Domain.Entities;

public partial class Dish
{
    private readonly List<DishIngredient> _ingredients = [];
    public IReadOnlyCollection<DishIngredient> Ingredients => _ingredients.AsReadOnly();

    public Dish(
        int dishCategoryId, 
        string dishName, 
        decimal unitPrice, 
        string? dishDescription = null)
    {
        if (dishCategoryId <= 0)
        {
            throw new ArgumentException("La categoria del piatto non è valida.");
        }

        if (string.IsNullOrWhiteSpace(dishName))
        {
            throw new ArgumentException("Il nome del piatto è obbligatorio.");
        }

        if (unitPrice < 0)
        {
            throw new ArgumentException("Il prezzo non può essere negativo.");
        }

        DishCategoryID = dishCategoryId;
        DishName = dishName.Trim();
        UnitPrice = unitPrice;
        DishDescription = dishDescription?.Trim();
        IsAvailable = true;
    }

    private Dish() { }

    public static Dish Rehydrate(
        int dishId,
        int dishCategoryId,
        string dishName,
        string? dishDescription,
        decimal unitPrice,
        bool isAvailable,
        IEnumerable<DishIngredient>? ingredients = null)
    {
        var dish = new Dish
        {
            DishID = dishId,
            DishCategoryID = dishCategoryId,
            DishName = dishName,
            DishDescription = dishDescription,
            UnitPrice = unitPrice,
            IsAvailable = isAvailable
        };

        if (ingredients is not null)
            dish._ingredients.AddRange(ingredients);

        return dish;
    }

    public void UpdateDetails(
        string newName, 
        string? newDescription, 
        int newCategoryId)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("Il nome del piatto è obbligatorio.");
        }

        if (newCategoryId <= 0)
        {
            throw new ArgumentException("Categoria non valida.");
        }

        DishName = newName.Trim();
        DishDescription = newDescription?.Trim();
        DishCategoryID = newCategoryId;
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice < 0)
        {
            throw new ArgumentException("Il prezzo non può essere negativo.");
        }

        UnitPrice = newPrice;
    }

    public void MarkAsAvailable() => IsAvailable = true;
    public void MarkAsUnavailable() => IsAvailable = false;

    public void AddIngredient(int ingredientId, int displayOrder)
    {
        if (displayOrder <= 0)
        {
            throw new ArgumentException("L'ordine di visualizzazione deve essere maggiore di zero.");
        }

        if (_ingredients.Any(i => i.IngredientID == ingredientId))
        {
            throw new InvalidOperationException("Ingrediente già presente in questo piatto.");
        }

        _ingredients.Add(new DishIngredient(ingredientId, displayOrder));
    }
}