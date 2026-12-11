using IalsPizza.Application.DTOs.Order;

namespace IalsPizza.Application.Interfaces.Repositories;

public interface IOrderApplicationService
{
    Task<OrderDto?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<OrderDto> UpdateAsync(UpdateOrderRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int orderId, CancellationToken cancellationToken = default);
}
