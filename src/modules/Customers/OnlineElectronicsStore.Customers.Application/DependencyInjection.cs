using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

[assembly: InternalsVisibleTo("OnlineElectronicsStore.Customers.Infrastructure")]
[assembly: InternalsVisibleTo("OnlineElectronicsStore.Customers.UI")]
[assembly: InternalsVisibleTo("OnlineElectronicsStore.Tests")]

namespace OnlineElectronicsStore.Customers.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCustomersApplication(this IServiceCollection services)
        => services.AddSingleton<CustomerService>();
}
