namespace IalsPizza.Domain.Entities;

public partial class Dish
{
    private readonly List<DishIngredient> _ingredients = [];
    public IReadOnlyCollection<DishIngredient> Ingredients => _ingredients.AsReadOnly();

    public Dish(int dishCategoryId, string dishName, decimal unitPrice, bool isAvailable = true, string? dishDescription = null)
    {
        ValidateDetails(dishCategoryId, dishName, unitPrice);

        DishCategoryId = dishCategoryId;
        DishName = dishName.Trim();
        DishDescription = dishDescription?.Trim();
        UnitPrice = unitPrice;
        IsAvailable = isAvailable;
    }

    private Dish() { }

    public static Dish Rehydrate(int dishId, int dishCategoryId, string dishName, string? dishDescription, decimal unitPrice, bool isAvailable, IEnumerable<DishIngredient>? ingredients = null)
    {
        var dish = new Dish
        {
            DishId = dishId,
            DishCategoryId = dishCategoryId,
            DishName = dishName,
            DishDescription = dishDescription,
            UnitPrice = unitPrice,
            IsAvailable = isAvailable
        };

        if (ingredients is not null)
        {
            dish._ingredients.AddRange(ingredients); 
        }

        return dish;
    }

    public void UpdateDetails(int dishCategoryId, string dishName, string? dishDescription, decimal unitPrice, bool isAvailable)
    {
        ValidateDetails(dishCategoryId, dishName, unitPrice);

        DishCategoryId = dishCategoryId;
        DishName = dishName.Trim();
        DishDescription = dishDescription?.Trim();
        UnitPrice = unitPrice;
        IsAvailable = isAvailable;
    }

    public void AssignId(int dishId)
    {
        if (dishId <= 0)
        {
            throw new ArgumentException("L'identificativo del piatto non è valido.");
        }

        if (DishId != 0)
        {
            throw new InvalidOperationException("L'identificativo del piatto è già stato assegnato.");
        }

        DishId = dishId;
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice < 0)
        {
            throw new ArgumentException("Il prezzo non può essere negativo.");
        }

        UnitPrice = newPrice;
    }

    public void MarkAsAvailable()
    {
        IsAvailable = true;
    }

    public void MarkAsUnavailable()
    {
        IsAvailable = false;
    } 

    public void AddIngredient(int ingredientId, int displayOrder)
    {
        if (ingredientId <= 0)
        {
            throw new ArgumentException("L'ingrediente non è valido.");
        }

        if (displayOrder <= 0)
        {
            throw new ArgumentException("L'ordine di visualizzazione deve essere maggiore di zero.");
        }

        if (_ingredients.Any(i => i.IngredientId == ingredientId))
        {
            throw new InvalidOperationException("Ingrediente già presente in questo piatto.");
        }

        if (_ingredients.Any(i => i.DisplayOrder == displayOrder))
        {
            throw new InvalidOperationException("Ordine di visualizzazione già utilizzato.");
        }

        _ingredients.Add(new DishIngredient(ingredientId, displayOrder));
    }

    public void RemoveIngredient(int ingredientId)
    {
        var ingredient = _ingredients.FirstOrDefault(i => i.IngredientId == ingredientId);

        if (ingredient is null)
        {
            throw new InvalidOperationException("Ingrediente non presente in questo piatto.");
        }

        _ingredients.Remove(ingredient);

        for (int i = 0; i < _ingredients.Count; i++)
        {
            _ingredients[i].ChangeDisplayOrder(i + 1);
        }
    }

    public void ReplaceIngredients(IEnumerable<int> ingredientIds)
    {
        ArgumentNullException.ThrowIfNull(ingredientIds);

        var ids = ingredientIds.ToList();

        if (ids.Any(id => id <= 0))
        {
            throw new ArgumentException("Uno o più ID ingrediente non sono validi.");
        }

        if (ids.Distinct().Count() != ids.Count)
        {
            throw new InvalidOperationException("Non è possibile associare più volte lo stesso ingrediente.");
        }

        _ingredients.Clear();

        for (var index = 0; index < ids.Count; index++)
        {
            AddIngredient(ids[index], index + 1);
        }
    }

    private static void ValidateDetails(int dishCategoryId, string dishName, decimal unitPrice)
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
    }
}