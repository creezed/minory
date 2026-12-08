using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore.Catalog.UI;

public static class CatalogModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Каталог", "Товары и категории",
        [new("catalog", "Каталог", "catalog", 10, typeof(CatalogPageModel)),
         new("categories", "Категории", "categories", 11, typeof(CategoryPageModel))],
        ["pack://application:,,,/OnlineElectronicsStore.Catalog.UI;component/Templates.xaml"]);
}
