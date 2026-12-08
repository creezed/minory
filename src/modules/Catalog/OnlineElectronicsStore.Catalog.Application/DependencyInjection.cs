using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

[assembly: InternalsVisibleTo("OnlineElectronicsStore.Catalog.Infrastructure")]
[assembly: InternalsVisibleTo("OnlineElectronicsStore.Catalog.UI")]
[assembly: InternalsVisibleTo("OnlineElectronicsStore.Tests")]

namespace OnlineElectronicsStore.Catalog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogApplication(this IServiceCollection services)
        => services.AddSingleton<CatalogService>().AddSingleton<CatalogPrices>().AddSingleton<CatalogTransfer>();
}
