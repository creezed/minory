using System.Windows;
using System.Windows.Controls;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Exchange.UI;

public partial class CurrencyPicker : UserControl
{
    public CurrencyPicker() => InitializeComponent();

    private async void SelectCurrency(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || DataContext is not CurrencyPickerModel model ||
            Currencies.SelectedValue is not Currency currency || model.Current == currency)
            return;

        Currencies.IsEnabled = false;
        try
        {
            await model.SelectAsync(currency);
        }
        finally
        {
            Currencies.SetCurrentValue(ComboBox.SelectedValueProperty, model.Current);
            Currencies.IsEnabled = true;
        }
    }
}
