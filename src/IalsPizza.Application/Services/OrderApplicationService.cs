using IalsPizza.Application.DTOs.Order;
using IalsPizza.Application.Interfaces.Notifications;
using IalsPizza.Application.Interfaces.Repositories;
using IalsPizza.Application.Mappings;
using IalsPizza.Domain.Entities;
using IalsPizza.Domain.Repositories;
using IalsPizza.Domain.Shared;

namespace IalsPizza.Application.Services;

public class OrderApplicationService : IOrderApplicationService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ITableRepository _tableRepository;
    private readonly IDishRepository _dishRepository;
    private readonly IOrderUpdateNotifier _orderUpdateNotifier;

    public OrderApplicationService(IOrderRepository orderRepository, 
                                   ITableRepository tableRepository, 
                                   IDishRepository dishRepository, 
                                   IOrderUpdateNotifier orderUpdateNotifier)
    {
        _orderRepository = orderRepository;
        _tableRepository = tableRepository;
        _dishRepository = dishRepository;
        _orderUpdateNotifier = orderUpdateNotifier;
    }

    public async Task<OrderDetailDto?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);

        if (order == null)
        {
            return null;
        }

        return order.ToDto();
    }

    public async Task<OrderDetailDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var table = await _tableRepository.GetByIdAsync(request.TableId, cancellationToken)
            ?? throw new InvalidOperationException($"Il tavolo con id '{request.TableId}' non esiste.");


        if (await _orderRepository.HasOpenOrderForTableAsync(request.TableId, cancellationToken))
        {
            throw new InvalidOperationException($"Il tavolo '{table.TableCode}' ha già un ordine aperto.");
        }

        if (request.OrderLines.Count == 0)
        {
            throw new InvalidOperationException("Non è possibile creare un ordine senza piatti.");
        }

        var order = new Order(
            tableId: table.TableId,
            orderDate: DateTime.Now,
            closedAt: null);

        foreach (var requestLine in request.OrderLines)
        {
            var dish = await _dishRepository.GetByIdAsync(requestLine.DishId, cancellationToken)
                ??  throw new InvalidOperationException($"Il piatto con id '{requestLine.DishId}' non esiste.");

            if (!dish.IsAvailable)
            {
                throw new InvalidOperationException(
                    $"Il piatto '{dish.DishName}' non è attualmente disponibile.");
            }

            order.AddOrderLine(
                orderLineStatus: OrderLineStatuses.Pending,
                dishId: dish.DishId,
                dishName: dish.DishName,
                quantity: 1,
                unitPrice: dish.UnitPrice,
                orderLineNotes: requestLine.OrderLineNotes,
                orderLineDate: DateTime.Now);
        }

        await _orderRepository.AddAsync(order, cancellationToken);

        return order.ToDto();
    }

    public async Task<OrderDetailDto> UpdateAsync(UpdateOrderRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task ChangeOrderLineStatusAsync(int orderId, int orderLineId, OrderLineStatuses newStatus, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new KeyNotFoundException(
                $"L'ordine con id '{orderId}' non esiste.");

        var orderLine = order.OrderLines.FirstOrDefault(
            x => x.OrderLineID == orderLineId)
            ?? throw new InvalidOperationException(
                "La riga d'ordine non è presente in questo ordine.");

        var expectedStatus = orderLine.OrderLineStatusID;

        order.ChangeOrderLineStatus(orderLineId, newStatus);

        var updated = await _orderRepository.TryUpdateOrderLineStatusAsync(
            orderId,
            orderLineId,
            expectedStatus,
            newStatus,
            cancellationToken);

        if (!updated)
        {
            throw new InvalidOperationException(
                "La riga d'ordine è stata modificata da un altro dispositivo oppure l'ordine è stato chiuso.");
        }

        // Notifica agli altri client dopo il salvataggio
        await _orderUpdateNotifier.NotifyOrderLineStatusChangedAsync(orderId, orderLineId, cancellationToken);
    }

    public async Task DeleteAsync(int orderId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
