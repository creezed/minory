using OnlineElectronicsStore.Exchange.Application.Contracts;
using OnlineElectronicsStore.Exchange.Domain;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Exchange.Application;

internal interface ICurrencyRates
{
    Task<IReadOnlyList<CurrencyRate>> ListAsync(CancellationToken cancellationToken);
    Task SaveAsync(IReadOnlyList<CurrencyRate> rates, CancellationToken cancellationToken);
}

internal sealed class DisplayCurrency(ICurrencyRates rates, ISettingsService settings) : IDisplayCurrency
{
    public IReadOnlyDictionary<Currency, decimal> Rates { get; private set; } =
        new Dictionary<Currency, decimal> { [Currency.Rub] = 1m };

    public DateOnly? RateDate { get; private set; }
    public bool IsLive { get; private set; }
    public DateTimeOffset? FetchedAt { get; private set; }
    public Currency Current { get; private set; } = Currency.Rub;
    public event EventHandler? Changed;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        var entries = await rates.ListAsync(cancellationToken);
        var values = entries.Where(rate => rate.RublesPerUnit > 0).ToDictionary(rate => rate.Currency, rate => rate.RublesPerUnit);
        values[Currency.Rub] = 1m;
        Rates = values;
        RateDate = entries.Count == 0 ? null : entries.Max(rate => rate.Date);
        IsLive = entries.Any(rate => rate.IsLive);
        FetchedAt = entries.Count == 0 ? null : entries.Max(rate => rate.FetchedAt);
        if (Enum.TryParse<Currency>(settings.Current.DisplayCurrency, ignoreCase: true, out var currency)
            && Rates.ContainsKey(currency))
            Current = currency;

        Changed?.Invoke(this, EventArgs.Empty);
    }

    public async Task SelectAsync(Currency currency, CancellationToken cancellationToken = default)
    {
        if (Current == currency)
            return;
        if (!Rates.ContainsKey(currency))
            throw new InvalidOperationException("Для этой валюты нет курса.");

        await settings.UpdateAsync(current => current with { DisplayCurrency = currency.ToString() }, cancellationToken);
        Current = currency;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public Money Convert(Money amount)
    {
        if (amount.Code == Current)
            return amount;

        return new Money(amount.Amount * Rates[amount.Code] / Rates[Current], Current);
    }
}
