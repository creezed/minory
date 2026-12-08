using OnlineElectronicsStore.BuildingBlocks.Domain;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.Exchange.Application.Contracts;
using OnlineElectronicsStore.Orders.Application.Contracts;
using OnlineElectronicsStore.Orders.Domain;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Orders.Application;

internal interface IOrdersRepository : IOrdersQuery
{
    Task<Result> InsertAsync(Order order, CancellationToken token);
    Task<Result> ChangeStatusAsync(Guid id, OrderStatus status, CancellationToken token);
}

internal sealed record CustomerOption(CustomerId Id, string Name);
internal sealed record ProductOption(ProductId Id, string Name, Money Price);
internal sealed record OrderLineInput(ProductId Id, int Quantity);

internal sealed class OrdersService(IOrdersRepository store, ICustomersQuery customers, IProductsQuery products,
    IDisplayCurrency prices, IClock clock)
{
    internal Task<IReadOnlyList<OrderInfo>> ListAsync(CancellationToken token = default) => store.ListAsync(token);

    internal async Task<CustomerOption[]> CustomersAsync()
        => (await customers.ListAsync()).Select(c => new CustomerOption(c.Id, c.Name)).ToArray();

    internal async Task<ProductOption[]> ProductsAsync()
        => (await products.ListAsync()).Select(p => new ProductOption(p.Id, p.Details.Name, p.Price)).ToArray();

    internal async Task<Result> CreateAsync(CustomerId customer, IReadOnlyList<OrderLineInput> lines, CancellationToken token = default)
    {
        if (customer.IsEmpty || lines.Count == 0 || lines.Count > 200 ||
            lines.Any(line => line.Id.IsEmpty || line.Quantity is <= 0 or > 10000) ||
            lines.Select(line => line.Id).Distinct().Count() != lines.Count)
            return Result.Failure(Error.Validation("Выберите покупателя и добавьте товары с положительным количеством."));

        if (await customers.FindAsync(customer, token) is null)
            return Result.Failure(Error.Validation("Покупатель уже удалён."));

        var available = (await products.ListAsync(token)).ToDictionary(product => product.Id);
        if (lines.Any(line => !available.ContainsKey(line.Id)))
            return Result.Failure(Error.Validation("Один из товаров уже удалён."));

        var id = Guid.NewGuid();
        var order = new Order { Id = id, CustomerId = customer, CreatedAt = clock.Now,
            Number = $"ЗК-{id.ToString("N")[..10].ToUpperInvariant()}", Status = OrderStatus.New };
        foreach (var line in lines)
        {
            var price = available[line.Id].Price;
            order.Lines.Add(new OrderLine
            {
                OrderId = id, ProductId = line.Id, Quantity = line.Quantity, UnitPrice = price.Amount, Currency = price.Code,
            });
        }
        return await store.InsertAsync(order, token);
    }

    internal Task<Result> ChangeStatusAsync(Guid id, string status)
        => Enum.TryParse<OrderStatus>(status, out var next) && Enum.IsDefined(next)
            ? store.ChangeStatusAsync(id, next, default)
            : Task.FromResult(Result.Failure(Error.Validation("Выберите статус.")));

    internal static string[] NextStatuses(string status)
        => Enum.TryParse<OrderStatus>(status, out var current)
            ? Order.NextStatuses(current).Select(value => value.ToString()).ToArray() : [];

    internal static string Label(string status) => status switch
    {
        "New" => "Новый", "Confirmed" => "Подтверждён", "Fulfilled" => "Выполнен", "Cancelled" => "Отменён", _ => status,
    };

    internal Money Convert(Money value) => prices.Convert(value);
    internal Currency Currency => prices.Current;
    internal event EventHandler? PriceChanged { add => prices.Changed += value; remove => prices.Changed -= value; }
}
