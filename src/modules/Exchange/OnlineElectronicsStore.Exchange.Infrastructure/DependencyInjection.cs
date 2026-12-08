using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Exchange.Application;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;

namespace OnlineElectronicsStore.Exchange.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddExchangeInfrastructure(this IServiceCollection services)
        => services.AddExchangeApplication()
            .AddSingleton<IModelBuilderContributor, ExchangeModel>()
            .AddSingleton<IRateSource, CbrRateSource>()
            .AddSingleton<ICurrencyRates, CurrencyRateRepository>();
}
