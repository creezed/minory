using Microsoft.Extensions.DependencyInjection;

namespace OnlineElectronicsStore.Customers.UI;

public static class DependencyInjection
{
    public static IServiceCollection AddCustomersUi(this IServiceCollection services)
        => services.AddSingleton<CustomersPageModel>();
}
