namespace IalsPizza.Web.ViewModels.Tables;

public sealed record TableViewModel(
    int TableId,
    string TableCode,
    bool IsActive,
    int? OrderId = null,
    int DishCount = 0,
    DateTime? OpenedAt = null)
{
    public bool IsOccupied => OrderId.HasValue;
}
