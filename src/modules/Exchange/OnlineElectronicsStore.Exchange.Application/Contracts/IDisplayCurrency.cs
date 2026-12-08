using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Exchange.Application.Contracts;

public interface IDisplayCurrency
{
    Currency Current { get; }
    event EventHandler? Changed;
    Money Convert(Money amount);
}
