using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Orders.Application.Contracts;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore;

internal sealed record AnalyticsPeriod(string Label, int? Days);
internal sealed record OrderBucket(DateOnly Start, int Count);
internal sealed record CategoryBar(string Name, long Quantity, long Maximum);
internal sealed record AnalyticsData(OrderBucket[] Timeline, CategoryBar[] Categories, bool Monthly);

internal sealed class AnalyticsPageModel(IOrdersQuery orders, IProductsQuery products, IClock clock)
{
    internal static IReadOnlyList<AnalyticsPeriod> Periods { get; } =
        [new("Всё время", null), new("Последние 7 дней", 7), new("Последние 30 дней", 30), new("Последние 90 дней", 90)];

    private static readonly CategoryInfo AllCategories = new(Guid.Empty, "Все категории");
    private OrderInfo[] _orders = [];
    private Dictionary<ProductId, CategoryInfo> _categories = [];

    internal IReadOnlyList<CategoryInfo> Categories { get; private set; } = [AllCategories];

    internal async Task LoadAsync()
    {
        var ordersTask = orders.ListAsync();
        var productsTask = products.ListAsync();
        await Task.WhenAll(ordersTask, productsTask);
        _categories = (await productsTask).ToDictionary(product => product.Id,
            product => new CategoryInfo(product.Details.CategoryId, product.Category));
        Categories = [AllCategories, .. _categories.Values.Distinct().OrderBy(category => category.Name)];
        _orders = (await ordersTask).Where(order => order.Status != "Cancelled").ToArray();
    }

    internal AnalyticsData ForPeriod(AnalyticsPeriod period, CategoryInfo? category = null)
    {
        var today = DateOnly.FromDateTime(clock.Now.LocalDateTime);
        DateOnly? from = period.Days is int days ? today.AddDays(1 - days) : null;
        var dated = _orders.Select(order => (Order: order, Date: DateOnly.FromDateTime(order.CreatedAt.LocalDateTime)))
            .Where(item => from is null || item.Date >= from && item.Date <= today).ToArray();
        if (dated.Length == 0)
            return new AnalyticsData([], [], false);

        var first = from ?? dated.Min(item => item.Date);
        var last = from is null ? dated.Max(item => item.Date) : today;
        var monthly = last.DayNumber - first.DayNumber >= 90;
        var categoryId = category?.Id ?? Guid.Empty;
        var counts = dated.Where(item => categoryId == Guid.Empty ||
                item.Order.Lines.Any(line => _categories.GetValueOrDefault(line.ProductId)?.Id == categoryId))
            .GroupBy(item => monthly ? StartOfMonth(item.Date) : item.Date)
            .ToDictionary(group => group.Key, group => group.Count());
        var timeline = new List<OrderBucket>();
        var date = monthly ? StartOfMonth(first) : first;
        var end = monthly ? StartOfMonth(last) : last;
        while (true)
        {
            timeline.Add(new OrderBucket(date, counts.GetValueOrDefault(date)));
            if (date == end)
                break;
            date = monthly ? date.AddMonths(1) : date.AddDays(1);
        }

        var totals = dated.SelectMany(item => item.Order.Lines)
            .GroupBy(line => _categories.GetValueOrDefault(line.ProductId)?.Name ?? "Без категории")
            .Select(group => (Name: group.Key, Quantity: group.Sum(line => (long)line.Quantity)))
            .OrderByDescending(item => item.Quantity).ThenBy(item => item.Name).ToArray();
        var maximum = totals.Length == 0 ? 1 : totals[0].Quantity;
        var bars = totals.Select(item => new CategoryBar(item.Name, item.Quantity, maximum)).ToArray();
        return new AnalyticsData(timeline.ToArray(), bars, monthly);
    }

    private static DateOnly StartOfMonth(DateOnly date) => new(date.Year, date.Month, 1);
}
