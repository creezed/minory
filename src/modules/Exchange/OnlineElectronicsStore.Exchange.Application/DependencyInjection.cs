using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Exchange.Application.Contracts;

[assembly: InternalsVisibleTo("OnlineElectronicsStore.Exchange.Infrastructure")]
[assembly: InternalsVisibleTo("OnlineElectronicsStore.Exchange.UI")]
[assembly: InternalsVisibleTo("OnlineElectronicsStore.Tests")]

namespace OnlineElectronicsStore.Exchange.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddExchangeApplication(this IServiceCollection services)
        => services.AddSingleton<DisplayCurrency>()
            .AddSingleton<CurrencyRefresh>()
            .AddSingleton<IDisplayCurrency>(provider => provider.GetRequiredService<DisplayCurrency>());
}
