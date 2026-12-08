using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Exchange.Application;
using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore.Exchange.UI;

public static class ExchangeModule
{
    public static ModuleDescriptor Descriptor { get; } = new(
        Name: "Курсы валют",
        Description: "Учебный снимок курсов",
        Navigation: [new ModuleNavItem("exchange", "Курсы валют", "exchange", 40, typeof(ExchangePageModel))],
        TemplatesUris: ["pack://application:,,,/OnlineElectronicsStore.Exchange.UI;component/Templates.xaml"],
        HeaderModelType: typeof(CurrencyPickerModel),
        InitializeAsync: async services =>
        {
            await services.GetRequiredService<DisplayCurrency>().LoadAsync();
            services.GetRequiredService<CurrencyRefresh>().Start();
        },
        FooterModelType: typeof(RatesFooterModel));
}
