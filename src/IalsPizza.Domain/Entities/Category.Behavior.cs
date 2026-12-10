using IalsPizza.Domain.Utilities;

namespace IalsPizza.Domain.Entities;

public partial class Category
{
    public Category(string categoryName, string? categoryIcon)
    {
        ValidateDetails(categoryName);

        CategoryName = categoryName.Capitalize();
        ChangeIcon(categoryIcon);
    }

    private Category() { }

    public static Category Rehydrate(int categoryId, string categoryName, string? categoryIcon)
    {
        return new Category
        {
            CategoryId = categoryId,
            CategoryName = categoryName,
            CategoryIcon = categoryIcon
        };
    }

    public void UpdateDetails(string categoryName, string? categoryIcon)
    {
        ValidateDetails(categoryName);

        CategoryName = categoryName.Capitalize();
        ChangeIcon(categoryIcon);
    }

    public void AssignId(int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentException("L'identificativo della categoria non è valido.");
        }

        if (CategoryId != 0)
        {
            throw new InvalidOperationException("L'identificativo della categorua è già stato assegnato.");
        }

        CategoryId = categoryId;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("Il nuovo nome della categoria è obbligatorio.");
        }

        CategoryName = newName.Capitalize();
    }

    public void ChangeIcon(string? newIcon)
    {
        if (string.IsNullOrWhiteSpace(newIcon))
        {
            CategoryIcon = null;
            return;
        }

        var trimmed = newIcon.Trim();
        if (trimmed.Length > 50)
        {
            throw new ArgumentException("Il riferimento all'icona non può superare i 50 caratteri.");
        }

        CategoryIcon = trimmed;
    }

    private static void ValidateDetails(string categoryName)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            throw new ArgumentException("Il nome della categoria è obbligatorio.");
        }
    }
}
