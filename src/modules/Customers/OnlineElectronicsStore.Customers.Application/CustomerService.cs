using OnlineElectronicsStore.BuildingBlocks.Domain;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.Customers.Domain;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Customers.Application;

internal interface ICustomerRepository : ICustomersQuery
{
    Task<bool> SaveAsync(Customer customer, bool isNew, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(CustomerId id, CancellationToken cancellationToken);
}

internal sealed class CustomerService(ICustomerRepository repository)
{
    public async Task<Result<CustomerId>> SaveAsync(CustomerId? id, string name, string email, string phone,
        CancellationToken cancellationToken = default)
    {
        var customer = Customer.Create(id ?? CustomerId.New(), name, email, phone);
        if (customer.IsFailure)
            return Result<CustomerId>.Failure(customer.Error!);

        return await repository.SaveAsync(customer.Value, id is null, cancellationToken)
            ? Result<CustomerId>.Success(customer.Value.Id)
            : Result<CustomerId>.Failure(Error.NotFound("Покупатель уже удалён."));
    }

    public Task<Result> DeleteAsync(CustomerId id, CancellationToken cancellationToken = default)
        => repository.DeleteAsync(id, cancellationToken);
}
