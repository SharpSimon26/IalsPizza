namespace IalsPizza.Web.ViewModels.Tables;

public sealed record TableViewModel(
    int TableId,
    string TableCode,
    int? OrderId = null,
    int DishCount = 0,
    DateTime? OpenedAt = null)
{
    public bool IsOccupied => OrderId.HasValue;
}
