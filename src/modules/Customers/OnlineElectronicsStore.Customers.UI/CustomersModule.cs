using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore.Customers.UI;

public static class CustomersModule
{
    public static ModuleDescriptor Descriptor { get; } = new(
        Name: "Покупатели",
        Description: "Покупатели магазина",
        Navigation: [new ModuleNavItem("customers", "Покупатели", "customers", 30, typeof(CustomersPageModel))],
        TemplatesUris: ["pack://application:,,,/OnlineElectronicsStore.Customers.UI;component/Templates.xaml"]);
}
