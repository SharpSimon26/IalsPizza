namespace IalsPizza.Domain.Entities;

public partial class DishIngredient
{
    public int DishId { get; private set; }
    public int IngredientId { get; private set; }
    public int DisplayOrder {  get; private set; }
}
