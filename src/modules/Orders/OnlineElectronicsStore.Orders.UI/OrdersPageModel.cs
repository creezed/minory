using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using OnlineElectronicsStore.Orders.Application;
using OnlineElectronicsStore.Orders.Application.Contracts;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Orders.UI;

internal sealed record DisplayOrderLine(string Name, int Quantity, Money Price)
{
    public string Total => $"{Price.Amount * Quantity:N2} {Price.Code.ToString().ToUpperInvariant()}";
}

internal sealed record StatusOption(string Value, string Label);

internal sealed record DisplayOrder(OrderInfo Order, string Customer, DisplayOrderLine[] Lines, Currency Currency)
{
    public string Number => Order.Number;
    public string Date => Order.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy");
    public string Status => OrdersService.Label(Order.Status);
    public decimal Amount => Lines.Sum(line => line.Price.Amount * line.Quantity);
    public string Total => $"{Amount:N2} {Currency.ToString().ToUpperInvariant()}";
    public StatusOption[] Transitions => OrdersService.NextStatuses(Order.Status).Select(value => new StatusOption(value, OrdersService.Label(value))).ToArray();
}

internal sealed partial class OrdersPageModel : ObservableObject, ISearchablePage
{
    private readonly List<DisplayOrder> _rows = [];
    private OrderInfo[] _orders = [];
    private IReadOnlyDictionary<CustomerId, string> _customers = new Dictionary<CustomerId, string>();
    private IReadOnlyDictionary<ProductId, string> _products = new Dictionary<ProductId, string>();

    public OrdersPageModel(OrdersService service)
    {
        Service = service;
        Orders = CollectionViewSource.GetDefaultView(_rows);
        Orders.Filter = row => row is DisplayOrder order && Matches(order);
        service.PriceChanged += (_, _) => Render();
    }

    internal OrdersService Service { get; }
    public System.ComponentModel.ICollectionView Orders { get; }
    [ObservableProperty] public partial string? Search { get; set; }
    [ObservableProperty] public partial DisplayOrder? Selected { get; set; }
    [ObservableProperty] public partial string? Summary { get; set; }
    [ObservableProperty] public partial string? Message { get; set; }

    internal async Task LoadAsync()
    {
        _orders = (await Service.ListAsync()).ToArray();
        _customers = (await Service.CustomersAsync()).ToDictionary(c => c.Id, c => c.Name);
        _products = (await Service.ProductsAsync()).ToDictionary(p => p.Id, p => p.Name);
        Render();
    }

    partial void OnSearchChanged(string? value) => Refresh();

    private bool Matches(DisplayOrder order)
    {
        var term = Search?.Trim() ?? "";
        return order.Number.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            order.Customer.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
            order.Status.Contains(term, StringComparison.CurrentCultureIgnoreCase);
    }

    private void Render()
    {
        _rows.Clear();
        _rows.AddRange(_orders.Select(order => new DisplayOrder(order, _customers.GetValueOrDefault(order.Customer, "—"),
            order.Lines.Select(line => new DisplayOrderLine(_products.GetValueOrDefault(line.ProductId, "Товар"),
                line.Quantity, Service.Convert(line.Price))).ToArray(), Service.Currency)));
        Refresh();
    }

    private void Refresh()
    {
        var selected = Selected?.Order.Id;
        Orders.Refresh();
        var rows = Orders.Cast<DisplayOrder>().ToArray();
        Selected = rows.FirstOrDefault(row => row.Order.Id == selected) ?? rows.FirstOrDefault();
        var revenue = rows.Where(row => row.Order.Status == "Fulfilled").Sum(row => row.Amount);
        Summary = $"{rows.Length} из {_rows.Count}   ·   Выручка {revenue:N2} {Service.Currency.ToString().ToUpperInvariant()}";
    }
}
