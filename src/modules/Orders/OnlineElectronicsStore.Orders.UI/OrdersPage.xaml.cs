using System.Windows;
using System.Windows.Controls;

namespace OnlineElectronicsStore.Orders.UI;

public partial class OrdersPage : UserControl
{
    private OrdersPageModel Model => (OrdersPageModel)DataContext;
    public OrdersPage() => InitializeComponent();
    private async void Load(object sender, RoutedEventArgs e) => await Model.LoadAsync();

    private async void Add(object sender, RoutedEventArgs e)
    {
        var model = Model;
        NewOrder.IsEnabled = false;
        try
        {
            var customers = await model.Service.CustomersAsync();
            var products = await model.Service.ProductsAsync();
            if (!IsLoaded)
                return;
            var editor = new OrderEditor(model.Service, customers, products);
            if (editor.ShowOver(Window.GetWindow(this)) == true)
                await model.LoadAsync();
        }
        finally { NewOrder.IsEnabled = true; }
    }

    private async void ChangeStatus(object sender, RoutedEventArgs e)
    {
        var model = Model;
        if (model.Selected is not { } order || StatusPicker.SelectedItem is not StatusOption status)
            return;
        StatusTools.IsEnabled = false;
        try
        {
            var result = await model.Service.ChangeStatusAsync(order.Order.Id, status.Value);
            model.Message = result.IsSuccess ? "Статус изменён." : result.Error!.Message;
            await model.LoadAsync();
        }
        finally { StatusTools.IsEnabled = true; }
    }
}
