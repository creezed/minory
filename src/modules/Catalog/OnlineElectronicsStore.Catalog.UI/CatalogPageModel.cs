using System.ComponentModel;
using System.Globalization;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using OnlineElectronicsStore.Catalog.Application;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Catalog.UI;

internal sealed record CatalogRow(ProductInfo Product, Money DisplayPrice, string? Image)
{
    public string Name => Product.Details.Name;
    public string Sku => Product.Details.Sku;
    public string Category => Product.Category;
    public decimal Amount => DisplayPrice.Amount;
    public int Stock => Product.Details.Stock;
    public string StockState => Stock > 0 ? $"В наличии {Stock}" : "Нет в наличии";
    public string Price => $"{Amount:N2} {DisplayPrice.Code.ToString().ToUpperInvariant()}";
}

internal sealed partial class CatalogPageModel : ObservableObject, ISearchablePage
{
    private readonly List<CatalogRow> _rows = [];
    private readonly CatalogPrices _prices;
    private static readonly CategoryInfo All = new(Guid.Empty, "Все категории");
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");
    private decimal? _minimumAmount;
    private decimal? _maximumAmount;

    public CatalogPageModel(CatalogService service, CatalogPrices prices, CatalogTransfer transfer,
        ITableReport reports, ISettingsService settings, IAppLogger logger)
    {
        Service = service;
        Transfer = transfer;
        Reports = reports;
        Settings = settings;
        Logger = logger;
        _prices = prices;
        _prices.Changed += (_, _) => PriceChanged();
        Products = CollectionViewSource.GetDefaultView(_rows);
        Products.Filter = item => item is CatalogRow row && Matches(row);
    }

    internal CatalogService Service { get; }
    internal CatalogTransfer Transfer { get; }
    internal ITableReport Reports { get; }
    internal ISettingsService Settings { get; }
    internal IAppLogger Logger { get; }
    internal string ExportFolder => Settings.Current.ExportFolder;
    public ICollectionView Products { get; }
    public IReadOnlyList<CategoryInfo> Categories { get; private set; } = [All];

    [ObservableProperty] public partial string? Search { get; set; }
    [ObservableProperty] public partial CategoryInfo? CategoryFilter { get; set; }
    [ObservableProperty] public partial string? MinPrice { get; set; }
    [ObservableProperty] public partial string? MaxPrice { get; set; }
    [ObservableProperty] public partial bool InStock { get; set; }
    [ObservableProperty] public partial bool Grouped { get; set; }
    [ObservableProperty, NotifyPropertyChangedFor(nameof(LayoutLabel))] public partial bool Tiles { get; set; }
    [ObservableProperty, NotifyPropertyChangedFor(nameof(ListVisible))] public partial bool DetailsOpen { get; set; }
    [ObservableProperty] public partial CatalogRow? Selected { get; set; }
    [ObservableProperty] public partial string Summary { get; private set; } = "";
    [ObservableProperty] public partial string? PriceError { get; private set; }
    [ObservableProperty] public partial string? OperationMessage { get; set; }
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsBusy)), NotifyPropertyChangedFor(nameof(CanCancel))]
    public partial CancellationTokenSource? Operation { get; set; }
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsBusy))]
    public partial bool Loading { get; private set; }
    [ObservableProperty]
    public partial OperationProgress? Progress { get; set; }
    public bool IsBusy => Loading || CanCancel;
    public bool CanCancel => Operation is not null;
    public string LayoutLabel => Tiles ? "Таблица" : "Плитки";
    public bool ListVisible => !DetailsOpen;

    internal async Task LoadAsync(ProductId? preferred = null)
    {
        if (Loading)
            return;
        Loading = true;
        try
        {
            var categoryId = CategoryFilter?.Id;
            var selectedId = preferred ?? Selected?.Product.Id;
            var categories = await Service.CategoriesAsync();
            var products = await Service.ProductsAsync();
            Categories = [All, .. categories];
            OnPropertyChanged(nameof(Categories));
            CategoryFilter = Categories.FirstOrDefault(c => c.Id == categoryId) ?? All;
            _rows.Clear();
            _rows.AddRange(products.Select(ToRow));
            Refresh(selectedId);
        }
        finally
        {
            Loading = false;
        }
    }

    internal CatalogRow[] VisibleRows => Products.Cast<CatalogRow>().ToArray();

    internal TableReport CreateReport()
    {
        var filter = $"Поиск {Search ?? "—"} | {CategoryFilter?.Name ?? All.Name} | Цена {MinPrice ?? "—"}–{MaxPrice ?? "—"} | {(InStock ? "В наличии" : "Любой остаток")}";
        var rows = VisibleRows.Select(row => new object[] { row.Sku, row.Name, row.Category, row.Amount, row.Stock }).ToArray();
        return new TableReport("Каталог", filter, ["Артикул", "Товар", "Категория", $"Цена ({_prices.Currency.ToString().ToUpperInvariant()})", "Остаток"], rows, Summary);
    }

    partial void OnSearchChanged(string? value)
    {
        DetailsOpen = false;
        Refresh();
    }
    partial void OnCategoryFilterChanged(CategoryInfo? value) => Refresh();
    partial void OnMinPriceChanged(string? value) => Refresh();
    partial void OnMaxPriceChanged(string? value) => Refresh();
    partial void OnInStockChanged(bool value) => Refresh();

    partial void OnGroupedChanged(bool value)
    {
        if (value)
            Products.GroupDescriptions.Add(new PropertyGroupDescription(nameof(CatalogRow.Category)));
        else
            Products.GroupDescriptions.Clear();
        Refresh();
    }

    private CatalogRow ToRow(ProductInfo product)
        => new(product, _prices.Convert(product.Price), Service.ImagePath(product.Details.ImagePath));

    private void PriceChanged()
    {
        var id = Selected?.Product.Id;
        for (var index = 0; index < _rows.Count; index++)
            _rows[index] = ToRow(_rows[index].Product);
        Refresh(id);
    }

    private void Refresh(ProductId? selected = null)
    {
        selected ??= Selected?.Product.Id;
        var hasMin = TryBound(MinPrice, out _minimumAmount);
        var hasMax = TryBound(MaxPrice, out _maximumAmount);
        PriceError = !hasMin || !hasMax || _minimumAmount > _maximumAmount
            ? "Проверьте диапазон цен." : null;
        Products.Refresh();
        var visible = VisibleRows;
        Selected = visible.FirstOrDefault(row => row.Product.Id == selected) ?? visible.FirstOrDefault();
        if (DetailsOpen && Selected?.Product.Id != selected)
            DetailsOpen = false;
        var total = visible.Sum(row => row.Amount);
        var code = _prices.Currency.ToString().ToUpperInvariant();
        var average = visible.Length == 0 ? 0m : total / visible.Length;
        Summary = $"{visible.Length} из {_rows.Count} · Сумма {total:N2} {code} · Средняя {average:N2} {code}";
    }

    private bool Matches(CatalogRow row)
    {
        var term = Search?.Trim();
        if (!string.IsNullOrEmpty(term) && !row.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase) &&
            !row.Sku.Contains(term, StringComparison.OrdinalIgnoreCase) &&
            !row.Product.Details.Brand.Contains(term, StringComparison.CurrentCultureIgnoreCase))
            return false;

        if (CategoryFilter is { Id: var id } && id != Guid.Empty && row.Product.Details.CategoryId != id)
            return false;
        if (InStock && row.Stock == 0)
            return false;

        return PriceError is not null ||
            ((!_minimumAmount.HasValue || row.Amount >= _minimumAmount) &&
             (!_maximumAmount.HasValue || row.Amount <= _maximumAmount));
    }

    internal static bool TryNumber(string? text, out decimal amount)
    {
        const NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign |
            NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
        return decimal.TryParse(text, style, CultureInfo.CurrentCulture, out amount)
            || decimal.TryParse(text, style, Russian, out amount)
            || decimal.TryParse(text, style, CultureInfo.InvariantCulture, out amount);
    }

    private static bool TryBound(string? text, out decimal? amount)
    {
        amount = null;
        if (string.IsNullOrWhiteSpace(text))
            return true;
        if (!TryNumber(text, out var parsed) || parsed < 0)
            return false;
        amount = parsed;
        return true;
    }
}
