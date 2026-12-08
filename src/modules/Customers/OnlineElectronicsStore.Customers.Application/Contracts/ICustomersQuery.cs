using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Customers.Application.Contracts;

public sealed record CustomerDetails(CustomerId Id, string Name, string Email, string Phone);

public interface ICustomersQuery
{
    Task<IReadOnlyList<CustomerDetails>> ListAsync(CancellationToken cancellationToken = default);
    Task<CustomerDetails?> FindAsync(CustomerId id, CancellationToken cancellationToken = default);
}
