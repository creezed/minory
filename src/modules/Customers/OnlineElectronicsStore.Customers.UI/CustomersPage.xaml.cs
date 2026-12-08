using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.DesignSystem;

namespace OnlineElectronicsStore.Customers.UI;

public partial class CustomersPage : UserControl
{
    private CustomersPageModel Model => (CustomersPageModel)DataContext;

    public CustomersPage() => InitializeComponent();

    private async void LoadCustomers(object sender, RoutedEventArgs e) => await Model.LoadAsync();

    private async void Add(object sender, RoutedEventArgs e) => await OpenEditorAsync(null);

    private async void Edit(object sender, RoutedEventArgs e)
    {
        if (Model.Selected is { } customer)
            await OpenEditorAsync(customer);
    }

    private void AnimateSelection(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is CustomersPageModel { IsBusy: false } && e.AddedItems.Count != 0 &&
            SystemParameters.ClientAreaAnimation)
            DetailsContent?.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0.65, 1, TimeSpan.FromMilliseconds(160)) { FillBehavior = FillBehavior.Stop });
    }

    private async void EditWithMouse(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || GetRowCustomer(e.OriginalSource) is not { } customer)
            return;

        e.Handled = true;
        await OpenEditorAsync(customer);
    }

    private async void EditWithKeyboard(object sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.F2 or Key.Enter) || Keyboard.Modifiers != ModifierKeys.None ||
            GetRowCustomer(e.OriginalSource) is not { } customer)
            return;

        e.Handled = true;
        await OpenEditorAsync(customer);
    }

    private CustomerDetails? GetRowCustomer(object source)
        => source is DependencyObject element && ItemsControl.ContainerFromElement(CustomerTable, element) is DataGridRow row
            ? row.Item as CustomerDetails
            : null;

    private async Task OpenEditorAsync(CustomerDetails? customer)
    {
        var model = Model;
        var dialog = new CustomerEditor(model.Editor, customer);
        if (dialog.ShowOver(Window.GetWindow(this)) != true || dialog.SavedId is not { } id)
            return;

        await model.ApplySavedCustomerAsync(id, isNew: customer is null);
        if (model.Selected is { } selected && selected.Id == id)
            CustomerTable.ScrollIntoView(selected);
    }

    private async void Delete(object sender, RoutedEventArgs e)
    {
        var model = Model;
        var window = Window.GetWindow(this);
        if (model.Selected is not { } customer ||
            !DialogWindow.ConfirmRemoval(window, "Удаление покупателя", $"Удалить покупателя «{customer.Name}»?"))
            return;

        var result = await model.DeleteAsync(customer.Id);
        if (result.IsFailure && window is { IsVisible: true })
            DialogWindow.ShowMessage(window, "Удаление покупателя", result.Error!.Message);
    }
}
