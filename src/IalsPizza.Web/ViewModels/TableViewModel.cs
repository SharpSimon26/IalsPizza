namespace IalsPizza.Web.ViewModels;

public sealed record TableViewModel(
    int TableId,
    string TableCode,
    int? OrderId = null,
    int DishCount = 0,
    string? OpenedAt = null)
{
    public bool IsOccupied => OrderId.HasValue;
}
