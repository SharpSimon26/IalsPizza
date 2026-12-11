using IalsPizza.Application.DTOs.Order;

namespace IalsPizza.Application.Interfaces.Queries;

public interface IOrderQueries
{
    Task<IReadOnlyList<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderWithStatusDto>> GetOrdersWithStatusAsync(CancellationToken cancellationToken = default);
}
