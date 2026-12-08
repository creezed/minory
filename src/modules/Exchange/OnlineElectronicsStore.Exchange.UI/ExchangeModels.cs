using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OnlineElectronicsStore.Exchange.Application;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Exchange.UI;

internal sealed record CurrencyOption(Currency Currency)
{
    public string Code => Currency.ToString().ToUpperInvariant();
}

internal sealed class CurrencyPickerModel(DisplayCurrency displayCurrency)
{
    public Currency Current => displayCurrency.Current;
    public CurrencyOption[] Options { get; } = displayCurrency.Rates.Keys.Order()
        .Select(currency => new CurrencyOption(currency)).ToArray();

    public Task SelectAsync(Currency currency) => displayCurrency.SelectAsync(currency);
}

internal sealed record RateRow(string Code, decimal Rubles, decimal Converted);

internal sealed partial class ExchangePageModel : ObservableObject
{
    private readonly DisplayCurrency _display;
    private readonly CurrencyRefresh _refresh;

    public ExchangePageModel(DisplayCurrency display, CurrencyRefresh refresh)
    {
        _display = display;
        _refresh = refresh;
        _display.Changed += (_, _) => OnPropertyChanged(nameof(Rows));
        _refresh.Changed += (_, _) =>
        {
            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(Progress));
            UpdateRatesCommand.NotifyCanExecuteChanged();
        };
    }

    public string Status => _refresh.IsBusy ? "" : _refresh.Status;
    public OperationProgress? Progress => _refresh.IsBusy ? OperationProgress.Indeterminate(_refresh.Status) : null;
    private bool CanUpdateRates() => !_refresh.IsBusy;

    [RelayCommand(CanExecute = nameof(CanUpdateRates), IncludeCancelCommand = true)]
    private Task UpdateRatesAsync(CancellationToken token) => _refresh.RefreshAsync(token);

    public RateRow[] Rows => _display.Rates.OrderBy(pair => pair.Key)
        .Select(pair => new RateRow(pair.Key.ToString().ToUpperInvariant(), pair.Value,
            _display.Convert(new Money(1, pair.Key)).Amount)).ToArray();
}

internal sealed class RatesFooterModel : ObservableObject
{
    private readonly DisplayCurrency _display;

    public RatesFooterModel(DisplayCurrency display)
    {
        _display = display;
        display.Changed += (_, _) => OnPropertyChanged(nameof(Text));
    }

    public string Text => _display.FetchedAt is { } updated
        ? $"Курсы ЦБ · обновлены {updated.ToLocalTime():dd.MM HH:mm}"
        : _display.RateDate is { } date ? $"Учебные курсы · {date:dd.MM.yyyy}" : "Курсы недоступны";
}
