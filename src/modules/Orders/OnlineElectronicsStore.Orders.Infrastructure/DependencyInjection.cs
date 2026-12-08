using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Orders.Application;
using OnlineElectronicsStore.Orders.Application.Contracts;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;

namespace OnlineElectronicsStore.Orders.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersInfrastructure(this IServiceCollection services)
        => services.AddOrdersApplication()
            .AddSingleton<IModelBuilderContributor, OrdersModel>()
            .AddSingleton<IOrdersRepository, OrdersRepository>()
            .AddSingleton<IOrdersQuery>(provider => provider.GetRequiredService<IOrdersRepository>());
}
