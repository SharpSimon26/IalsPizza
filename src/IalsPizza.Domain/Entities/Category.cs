namespace IalsPizza.Domain.Entities;

public partial class Category
{
    public int CategoryId { get; private set; }
    public string CategoryName { get; private set; } = string.Empty;
    public string? CategoryIcon { get; private set; }
}
