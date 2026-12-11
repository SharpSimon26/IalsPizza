using IalsPizza.Application.DTOs.Order;

namespace IalsPizza.Application.Interfaces.Queries;

public interface IOrderQueries
{
    Task<IReadOnlyList<OrderSummaryDto>> GetOrdersSummaryAsync(CancellationToken cancellationToken = default);
    Task<OrderDetailDto?> GetOrderDetailsAsync(CancellationToken cancellationToken = default);
}
