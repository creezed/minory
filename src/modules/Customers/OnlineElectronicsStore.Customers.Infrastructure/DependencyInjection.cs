using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Customers.Application;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;

namespace OnlineElectronicsStore.Customers.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCustomersInfrastructure(this IServiceCollection services)
        => services.AddCustomersApplication()
            .AddSingleton<IModelBuilderContributor, CustomersModel>()
            .AddSingleton<ICustomerRepository, CustomerRepository>()
            .AddSingleton<ICustomersQuery>(provider => provider.GetRequiredService<ICustomerRepository>());
}
