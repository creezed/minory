using Microsoft.Extensions.DependencyInjection;

namespace OnlineElectronicsStore.Orders.UI;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersUi(this IServiceCollection services)
        => services.AddSingleton<OrdersPageModel>();
}
