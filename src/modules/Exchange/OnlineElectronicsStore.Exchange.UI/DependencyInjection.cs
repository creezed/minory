using Microsoft.Extensions.DependencyInjection;

namespace OnlineElectronicsStore.Exchange.UI;

public static class DependencyInjection
{
    public static IServiceCollection AddExchangeUi(this IServiceCollection services)
        => services.AddSingleton<CurrencyPickerModel>()
            .AddSingleton<ExchangePageModel>()
            .AddSingleton<RatesFooterModel>();
}
