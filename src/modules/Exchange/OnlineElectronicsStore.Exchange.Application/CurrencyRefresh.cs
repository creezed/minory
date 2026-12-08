using OnlineElectronicsStore.Exchange.Domain;
using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore.Exchange.Application;

internal interface IRateSource
{
    Task<IReadOnlyList<CurrencyRate>> FetchAsync(CancellationToken token);
}

internal sealed class CurrencyRefresh(IRateSource source, ICurrencyRates store, DisplayCurrency display,
    ISettingsService settings, IClock clock, IAppLogger logger) : IDisposable
{
    private readonly CancellationTokenSource _stop = new();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private DateTimeOffset _lastAttempt = DateTimeOffset.MinValue;
    private Task? _scheduled;

    internal string Status { get; private set; } = "";
    internal bool IsBusy { get; private set; }
    internal event EventHandler? Changed;

    internal void Start() => _scheduled ??= RunPeriodicallyAsync(_stop.Token);

    internal async Task RefreshAsync(CancellationToken token)
    {
        using var operation = CancellationTokenSource.CreateLinkedTokenSource(token, _stop.Token);
        if (!await _gate.WaitAsync(0, operation.Token))
            return;

        _lastAttempt = clock.Now;
        IsBusy = true;
        SetStatus("Обновление курсов…");
        try
        {
            var rates = await source.FetchAsync(operation.Token);
            await store.SaveAsync(rates, operation.Token);
            await display.LoadAsync();
            SetStatus("Курсы обновлены.");
        }
        catch (OperationCanceledException) when (operation.IsCancellationRequested)
        {
            SetStatus("Обновление отменено.");
        }
        catch (Exception exception)
        {
            await Task.Run(() => logger.Error("Не удалось обновить курсы.", exception));
            SetStatus("Курсы недоступны. Используются сохранённые значения.");
        }
        finally
        {
            IsBusy = false;
            _gate.Release();
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    private void SetStatus(string status)
    {
        Status = status;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private async Task RunPeriodicallyAsync(CancellationToken token)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        try
        {
            while (await timer.WaitForNextTickAsync(token))
            {
                var current = settings.Current;
                if (current.AutoRefreshRates && clock.Now - _lastAttempt >= TimeSpan.FromMinutes(Math.Max(1, current.AutoRefreshIntervalMinutes)))
                    await RefreshAsync(token);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
    }

    public void Dispose()
    {
        _stop.Cancel();
        _stop.Dispose();
    }
}
