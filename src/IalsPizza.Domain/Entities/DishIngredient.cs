namespace IalsPizza.Domain.Entities;

public partial class DishIngredient
{
    public int DishID { get; private set; }
    public int IngredientID { get; private set; }
    public int DisplayOrder {  get; private set; }
}
