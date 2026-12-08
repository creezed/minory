using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore.Orders.UI;

public static class OrdersModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Заказы", "Заказы покупателей",
        [new("orders", "Заказы", "orders", 20, typeof(OrdersPageModel))],
        ["pack://application:,,,/OnlineElectronicsStore.Orders.UI;component/Templates.xaml"]);
}
