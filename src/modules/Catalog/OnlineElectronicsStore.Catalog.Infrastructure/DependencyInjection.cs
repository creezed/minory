using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Catalog.Application;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;

namespace OnlineElectronicsStore.Catalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogInfrastructure(this IServiceCollection services)
        => services.AddCatalogApplication()
            .AddSingleton<IModelBuilderContributor, CatalogModel>()
            .AddSingleton<ICatalogRepository, CatalogRepository>()
            .AddSingleton<ICatalogFile, CatalogFile>()
            .AddSingleton<ICatalogSource, WebCatalogSource>()
            .AddSingleton<IProductsQuery>(provider => provider.GetRequiredService<ICatalogRepository>());

    public static Task PrepareCatalogImagesAsync(this IServiceProvider provider)
        => Task.Run(async () =>
        {
            var files = provider.GetRequiredService<IFileStorage>();
            for (var index = 0; index < CatalogModel.Names.Length; index++)
            {
                var file = CatalogModel.ImageName(index);
                await files.ExtractEmbeddedImageAsync($"OnlineElectronicsStore.Catalog.Infrastructure.Images.{file}", file);
            }
        });
}
