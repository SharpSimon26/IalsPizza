using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Shared;

namespace IalsPizza.Domain.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<bool> HasOpenOrderForTableAsync(int tableId, CancellationToken cancellationToken = default);
    Task<int> AddAsync(Order order, CancellationToken cancellationToken = default);
    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
    Task<bool> TryUpdateOrderLineStatusAsync(int orderId, int orderLineId, OrderLineStatuses expectedStatus, OrderLineStatuses newStatus, CancellationToken cancellationToken = default);
    Task DeleteAsync(int orderId, CancellationToken cancellationToken = default);
}
