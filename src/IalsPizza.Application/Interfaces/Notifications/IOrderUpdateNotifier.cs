namespace IalsPizza.Application.Interfaces.Notifications;

public interface IOrderUpdateNotifier
{
    Task NotifyOrderLineStatusChangedAsync(int orderId, int orderLineId, CancellationToken cancellationToken = default);
}
