using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using OnlineElectronicsStore.DesignSystem;
using OnlineElectronicsStore.Orders.Application;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Orders.UI;

public partial class OrderEditor : DialogWindow
{
    private readonly OrdersService _service;
    private readonly ObservableCollection<Line> _lines = [];
    private bool _saving;
    private sealed record Line(ProductId Id, string Name, int Quantity);

    internal OrderEditor(OrdersService service, CustomerOption[] buyers, ProductOption[] products)
    {
        _service = service;
        InitializeComponent();
        Buyer.ItemsSource = buyers;
        Product.ItemsSource = products;
        Lines.ItemsSource = _lines;
        Buyer.SelectedIndex = 0;
        Product.SelectedIndex = 0;
        Closing += (_, args) => { if (_saving) args.Cancel = true; };
    }

    private void Add(object sender, RoutedEventArgs e)
    {
        if (Product.SelectedItem is not ProductOption product || !int.TryParse(Quantity.Text, out var quantity) ||
            quantity is <= 0 or > 10000)
        {
            ErrorText.Text = "Укажите товар и количество от 1 до 10 000.";
            return;
        }

        var line = _lines.FirstOrDefault(item => item.Id == product.Id);
        if (line is null)
            _lines.Add(new Line(product.Id, product.Name, quantity));
        else if (line.Quantity + quantity <= 10000)
            _lines[_lines.IndexOf(line)] = line with { Quantity = line.Quantity + quantity };
        else
        {
            ErrorText.Text = "Количество одной позиции не должно превышать 10 000.";
            return;
        }
        ErrorText.Text = "";
    }

    private void Remove(object sender, RoutedEventArgs e)
    {
        if (Lines.SelectedItem is Line line)
            _lines.Remove(line);
    }

    private void SearchProducts(object sender, TextChangedEventArgs e)
    {
        if (Product?.ItemsSource is null)
            return;
        var term = ((TextBox)sender).Text.Trim();
        var view = CollectionViewSource.GetDefaultView(Product.ItemsSource);
        view.Filter = item => item is ProductOption option && option.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase);
        if (Product.SelectedIndex < 0 && Product.Items.Count != 0)
            Product.SelectedIndex = 0;
    }

    private void ProductSearchSubmitted(object sender, RoutedEventArgs e)
    {
        Product.Focus();
        Product.IsDropDownOpen = Product.Items.Count != 0;
    }

    private async void Save(object sender, RoutedEventArgs e)
    {
        if (Buyer.SelectedItem is not CustomerOption buyer)
        {
            ErrorText.Text = "Выберите покупателя.";
            return;
        }
        _saving = true;
        Form.IsEnabled = false;
        try
        {
            var result = await _service.CreateAsync(buyer.Id, _lines.Select(line => new OrderLineInput(line.Id, line.Quantity)).ToArray());
            if (result.IsFailure)
                ErrorText.Text = result.Error!.Message;
            else
            {
                _saving = false;
                DialogResult = true;
            }
        }
        finally
        {
            _saving = false;
            Form.IsEnabled = true;
        }
    }
}
