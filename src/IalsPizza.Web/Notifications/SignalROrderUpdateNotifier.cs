
using IalsPizza.Application.Interfaces.Notifications;
using IalsPizza.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace IalsPizza.Web.Notifications;

public sealed class SignalROrderUpdateNotifier : IOrderUpdateNotifier
{
    private readonly IHubContext<OrderUpdatesHub> _hubContext;
    private readonly ILogger<SignalROrderUpdateNotifier> _logger;

    public SignalROrderUpdateNotifier(IHubContext<OrderUpdatesHub> hubContext, ILogger<SignalROrderUpdateNotifier> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task NotifyOrderLineStatusChangedAsync(
        int orderId,
        int orderLineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync(
                "OrderLineStatusChanged",
                orderId,
                orderLineId,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Impossibile inviare la notifica per la riga {OrderLineId} dell'ordine {OrderId}.",
                orderLineId,
                orderId);
        }
    }
}
