using IalsPizza.Application.DTOs.Order;

namespace IalsPizza.Application.Interfaces.Queries;

public interface IOrderQueries
{
    Task<IReadOnlyList<OrderSummaryDto>> GetOrdersSummaryAsync(CancellationToken cancellationToken = default);
    Task<OrderDetailDto?> GetOrderDetailsAsync(int orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderLineStatisticsDto>> GetOrderStatisticsAsync(CancellationToken cancellationToken = default);
}
