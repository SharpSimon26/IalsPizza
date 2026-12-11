using IalsPizza.Domain.Entities;

namespace IalsPizza.Domain.Repositories;

public interface IOrderLineStatusRepository
{
    Task<OrderLineStatus?> GetByNameAsync(string statusName, CancellationToken cancellationToken = default);
}
