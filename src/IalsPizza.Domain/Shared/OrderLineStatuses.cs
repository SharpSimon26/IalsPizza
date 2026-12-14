namespace IalsPizza.Domain.Shared;

public enum OrderLineStatuses
{
    Pending = 1,
    Preparing,
    ToServe,
    Served,
    Canceled,
}
