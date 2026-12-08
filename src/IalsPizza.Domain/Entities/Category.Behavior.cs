using IalsPizza.Domain.Utilities;

namespace IalsPizza.Domain.Entities;

public partial class Category
{
    public Category(string categoryName, string? categoryIcon)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            throw new ArgumentException("Il nome della categoria è obbligatorio.");
        }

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

    public void AssignId(int id)
    {
        if (CategoryId != 0)
        {
            throw new InvalidOperationException("L'ID è già stato assegnato.");
        }
            
        if (id <= 0)
        {
            throw new ArgumentException("ID non valido.");
        }

        CategoryId = id;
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
}
