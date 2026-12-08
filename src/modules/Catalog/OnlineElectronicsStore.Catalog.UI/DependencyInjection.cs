using Microsoft.Extensions.DependencyInjection;

namespace OnlineElectronicsStore.Catalog.UI;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogUi(this IServiceCollection services)
        => services.AddSingleton<CatalogPageModel>().AddSingleton<CategoryPageModel>();
}
