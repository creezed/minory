using System.ComponentModel;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.Exchange.Application.Contracts;
using OnlineElectronicsStore.Orders.Application.Contracts;

namespace OnlineElectronicsStore;

internal sealed record DashboardOrder(string Number, string Buyer, string Date, string Total);
internal sealed record PopularProduct(string Name, int Quantity);

internal sealed class DashboardPageModel : INotifyPropertyChanged
{
    private readonly IProductsQuery _products;
    private readonly ICustomersQuery _customers;
    private readonly IOrdersQuery _orders;
    private readonly IDisplayCurrency _prices;
    private IReadOnlyList<OrderInfo> _latest = [];
    private IReadOnlyDictionary<SharedKernel.CustomerId, string> _names = new Dictionary<SharedKernel.CustomerId, string>();

    public DashboardPageModel(IProductsQuery products, ICustomersQuery customers, IOrdersQuery orders, IDisplayCurrency prices)
    {
        _products = products;
        _customers = customers;
        _orders = orders;
        _prices = prices;
        prices.Changed += (_, _) => Render();
    }

    public int ProductCount { get; private set; }
    public int CustomerCount { get; private set; }
    public int OrderCount { get; private set; }
    public DashboardOrder[] Recent { get; private set; } = [];
    public PopularProduct[] Popular { get; private set; } = [];

    public event PropertyChangedEventHandler? PropertyChanged;

    internal async Task LoadAsync()
    {
        var products = await _products.ListAsync();
        var customers = await _customers.ListAsync();
        var orders = await _orders.ListAsync();
        ProductCount = products.Count;
        CustomerCount = customers.Count;
        OrderCount = orders.Count;
        _latest = orders.Take(5).ToArray();
        _names = customers.ToDictionary(customer => customer.Id, customer => customer.Name);
        var productNames = products.ToDictionary(product => product.Id, product => product.Details.Name);
        Popular = orders.Where(order => order.Status == "Fulfilled").SelectMany(order => order.Lines)
            .GroupBy(line => line.ProductId).Select(group => new PopularProduct(
                productNames.GetValueOrDefault(group.Key, "—"), group.Sum(line => line.Quantity)))
            .OrderByDescending(item => item.Quantity).ThenBy(item => item.Name).Take(5).ToArray();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        Render();
    }

    private void Render()
    {
        var code = _prices.Current.ToString().ToUpperInvariant();
        Recent = _latest.Select(order => new DashboardOrder(order.Number, _names.GetValueOrDefault(order.Customer, "—"),
            order.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy"),
            $"{order.Lines.Sum(line => _prices.Convert(line.Price).Amount * line.Quantity):N2} {code}")).ToArray();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Recent)));
    }
}
