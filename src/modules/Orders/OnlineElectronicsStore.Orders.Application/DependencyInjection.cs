using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("OnlineElectronicsStore.Orders.Infrastructure")]
[assembly: InternalsVisibleTo("OnlineElectronicsStore.Orders.UI")]
[assembly: InternalsVisibleTo("OnlineElectronicsStore.Tests")]

namespace OnlineElectronicsStore.Orders.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersApplication(this IServiceCollection services)
        => services.AddSingleton<OrdersService>();
}
