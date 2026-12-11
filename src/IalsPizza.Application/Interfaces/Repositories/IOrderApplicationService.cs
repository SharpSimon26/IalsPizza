using IalsPizza.Application.DTOs.Order;

namespace IalsPizza.Application.Interfaces.Repositories;

public interface IOrderApplicationService
{
    Task<OrderDetailDto?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<OrderDetailDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<OrderDetailDto> UpdateAsync(UpdateOrderRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int orderId, CancellationToken cancellationToken = default);
}
