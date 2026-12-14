using IalsPizza.Domain.Shared;

namespace IalsPizza.Application.DTOs.Order;

public sealed record OrderSummaryDto(
    int OrderId, 
    int TableId,
    string TableCode,
    int DishCount,
    int PendingCount,
    int PreparingCount,
    int ToServeCount,
    int ServedCount,
    int CanceledCount,
    DateTime OrderDate,
    DateTime? ClosedAt)
{
    public OrderLineStatuses Status
    {
        get
        {
            if (PendingCount > 0)
            {
                return OrderLineStatuses.Pending;
            }

            if (PreparingCount > 0)
            {
                return OrderLineStatuses.Preparing;
            }

            if (ToServeCount > 0)
            {
                return OrderLineStatuses.ToServe;
            }

            if (ServedCount > 0)
            {
                return OrderLineStatuses.Served;
            }

            return OrderLineStatuses.Canceled;
        }
    }
}
