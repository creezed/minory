using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Catalog.Infrastructure;
using OnlineElectronicsStore.Customers.Infrastructure;
using OnlineElectronicsStore.Exchange.Infrastructure;
using OnlineElectronicsStore.Orders.Infrastructure;
using OnlineElectronicsStore.Platform.Infrastructure;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;

namespace OnlineElectronicsStore;

internal static class StoreServices
{
    internal static IServiceCollection AddStore(
        this IServiceCollection services, Action<PlatformInfrastructureOptions>? configure = null)
        => services.AddPlatformInfrastructure(configure)
            .AddCatalogInfrastructure()
            .AddOrdersInfrastructure()
            .AddCustomersInfrastructure()
            .AddExchangeInfrastructure()
            .AddSingleton<IModelBuilderContributor, StoreRelations>();
}

public sealed class StoreDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // EF Core использует провайдер и после возврата контекста из фабрики.
        var services = new ServiceCollection().AddStore().BuildServiceProvider();
        return services.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext();
    }
}
