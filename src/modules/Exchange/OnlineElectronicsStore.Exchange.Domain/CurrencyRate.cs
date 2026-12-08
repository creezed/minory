using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Exchange.Domain;

public sealed record CurrencyRate(Currency Currency, decimal RublesPerUnit, DateOnly Date, bool IsLive = false,
    DateTimeOffset? FetchedAt = null);
