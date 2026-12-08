using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Catalog.Application;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Catalog.Infrastructure;
using OnlineElectronicsStore.Customers.Application;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.Customers.Infrastructure;
using OnlineElectronicsStore.Exchange.Application;
using OnlineElectronicsStore.Exchange.Application.Contracts;
using OnlineElectronicsStore.Exchange.Infrastructure;
using OnlineElectronicsStore.Orders.Application;
using OnlineElectronicsStore.Orders.Application.Contracts;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.Platform.Infrastructure;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;
using OnlineElectronicsStore.SharedKernel;
using Xunit;

namespace OnlineElectronicsStore.Tests.Integration;

public sealed class StorePersistenceTests
{
    [Fact]
    public async Task Fresh_database_is_seeded_and_customer_changes_survive_reopen()
    {
        using var store = new TestStore();
        CustomerId id;
        using (var services = store.Open())
        {
            await services.MigrateStoreAsync();
            var query = services.GetRequiredService<ICustomersQuery>();
            var editor = services.GetRequiredService<CustomerService>();

            Assert.Equal(20, (await query.ListAsync()).Count);
            Assert.True((await editor.SaveAsync(null, " ", "reader@example.test", "")).IsFailure);
            Assert.True((await editor.SaveAsync(null, "Тест", "ошибка", "")).IsFailure);

            var created = await editor.SaveAsync(null, " Тестовый покупатель ", "test@example.test", "");
            Assert.True(created.IsSuccess);
            id = created.Value;

            var saved = await query.FindAsync(id);
            Assert.Equal("Тестовый покупатель", saved?.Name);
            Assert.True((await editor.SaveAsync(id, "Тестовый покупатель", "updated@example.test", "")).IsSuccess);
        }

        using (var services = store.Open())
        {
            await services.MigrateStoreAsync();
            var query = services.GetRequiredService<ICustomersQuery>();
            var editor = services.GetRequiredService<CustomerService>();

            Assert.Equal(21, (await query.ListAsync()).Count);
            Assert.Equal("updated@example.test", (await query.FindAsync(id))?.Email);
            Assert.True((await editor.DeleteAsync(id)).IsSuccess);
            Assert.Null(await query.FindAsync(id));
            Assert.Equal("not_found", (await editor.SaveAsync(id, "Тест", "test@example.test", "")).Error?.Code);
        }
    }

    [Fact]
    public async Task Currency_conversion_uses_seeded_rates_and_restores_display_settings()
    {
        using var store = new TestStore();
        using (var services = store.Open())
        {
            await services.MigrateStoreAsync();
            var settings = services.GetRequiredService<ISettingsService>();
            await settings.LoadAsync();
            var exchange = services.GetRequiredService<DisplayCurrency>();
            await exchange.LoadAsync();

            Assert.Equal(6, exchange.Rates.Count);
            var events = 0;
            exchange.Changed += (_, _) => events++;
            await Task.WhenAll(exchange.SelectAsync(Currency.Usd), settings.UpdateAsync(current => current with { Theme = "Dark" }));
            Assert.Equal(1, events);
            Assert.Equal(new Money(100m, Currency.Usd), exchange.Convert(new Money(8000m, Currency.Rub)));
            Assert.Equal(new Money(117.50m, Currency.Usd), exchange.Convert(new Money(100m, Currency.Eur)));
        }

        using (var services = store.Open())
        {
            var settings = services.GetRequiredService<ISettingsService>();
            await settings.LoadAsync();
            var exchange = services.GetRequiredService<DisplayCurrency>();
            await exchange.LoadAsync();

            Assert.Equal("Dark", settings.Current.Theme);
            Assert.Equal(Currency.Usd, services.GetRequiredService<IDisplayCurrency>().Current);
        }
    }

    [Fact]
    public async Task Updated_catalog_photos_replace_cached_copies_and_keep_user_images()
    {
        using var store = new TestStore();
        using var services = store.Open();
        var storage = services.GetRequiredService<IFileStorage>();
        await services.PrepareCatalogImagesAsync();

        var bundledPath = storage.ResolvePath("catalog-01.png");
        var expected = await File.ReadAllBytesAsync(bundledPath);
        var userPath = storage.ResolvePath(await storage.CopyImageToAppFolderAsync(bundledPath));
        var old = expected.ToArray();
        old[^1] ^= 0xFF;
        await File.WriteAllBytesAsync(bundledPath, old);

        await services.PrepareCatalogImagesAsync();
        Assert.Equal(expected, await File.ReadAllBytesAsync(bundledPath));
        Assert.Equal(expected, await File.ReadAllBytesAsync(userPath));

        File.SetLastWriteTimeUtc(bundledPath, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var unchanged = File.GetLastWriteTimeUtc(bundledPath);
        await services.PrepareCatalogImagesAsync();
        Assert.Equal(unchanged, File.GetLastWriteTimeUtc(bundledPath));
    }

    [Fact]
    public async Task Catalog_migrates_with_sixty_products_and_images_and_roundtrips_files()
    {
        using var store = new TestStore();
        using var services = store.Open();
        await services.MigrateStoreAsync();
        await services.PrepareCatalogImagesAsync();
        var catalog = services.GetRequiredService<CatalogService>();
        var rows = await services.GetRequiredService<IProductsQuery>().ListAsync();
        Assert.Equal(60, rows.Count);
        Assert.Equal(10, (await catalog.CategoriesAsync()).Count);
        Assert.All(rows, item => Assert.True(File.Exists(catalog.ImagePath(item.Details.ImagePath))));

        var first = rows[0];
        Assert.True((await catalog.SaveAsync(null, first.Details)).IsFailure);
        Assert.True((await catalog.DeleteCategoryAsync(first.Details.CategoryId)).IsFailure);
        var transfer = services.GetRequiredService<CatalogTransfer>();
        foreach (var extension in new[] { "csv", "json" })
        {
            var file = Path.Combine(store.DirectoryPath, $"catalog.{extension}");
            await transfer.ExportAsync(file, rows, default);
            var summary = await transfer.ImportAsync(file, new Progress<OperationProgress>(), default);
            Assert.Equal(new ImportSummary(0, 60, 0), summary);
        }

        var report = Path.Combine(store.DirectoryPath, "catalog.xlsx");
        await services.GetRequiredService<ITableReport>().WriteAsync(report,
            new TableReport("Каталог", "Все товары", ["Товар", "Цена"], [[first.Details.Name, first.Price.Amount]], "Всего 1"), default);
        using var package = System.IO.Compression.ZipFile.OpenRead(report);
        Assert.NotNull(package.GetEntry("xl/worksheets/sheet1.xml"));
    }

    [Fact]
    public async Task Orders_store_positions_and_allow_only_valid_status_changes()
    {
        using var store = new TestStore();
        using var services = store.Open();
        await services.MigrateStoreAsync();
        var orders = services.GetRequiredService<OrdersService>();
        var query = services.GetRequiredService<IOrdersQuery>();
        Assert.Equal(30, (await query.ListAsync()).Count);
        var customer = (await orders.CustomersAsync())[0];
        var product = (await orders.ProductsAsync())[0];

        Assert.True((await orders.CreateAsync(customer.Id, [new OrderLineInput(product.Id, 2)])).IsSuccess);
        var added = (await query.ListAsync()).First();
        Assert.Equal(product.Price, Assert.Single(added.Lines).Price);
        Assert.True((await orders.ChangeStatusAsync(added.Id, "Fulfilled")).IsFailure);
        Assert.True((await orders.ChangeStatusAsync(added.Id, "Confirmed")).IsSuccess);
        Assert.True((await orders.ChangeStatusAsync(added.Id, "Fulfilled")).IsSuccess);
        Assert.Equal("Fulfilled", (await query.ListAsync()).First().Status);
        Assert.True((await services.GetRequiredService<CatalogService>().DeleteAsync(product.Id)).IsFailure);
        Assert.Equal("У покупателя есть заказы.",
            (await services.GetRequiredService<CustomerService>().DeleteAsync(customer.Id)).Error?.Message);
    }

    [Fact]
    public async Task Analytics_reads_order_counts_and_category_quantities_from_sqlite()
    {
        using var store = new TestStore();
        using var services = store.Open();
        await services.MigrateStoreAsync();
        var model = new AnalyticsPageModel(services.GetRequiredService<IOrdersQuery>(),
            services.GetRequiredService<IProductsQuery>(), services.GetRequiredService<IClock>());
        await model.LoadAsync();

        var data = model.ForPeriod(AnalyticsPageModel.Periods[0]);
        Assert.Equal(23, data.Timeline.Sum(day => day.Count));
        Assert.Equal(61L, data.Categories.Sum(category => category.Quantity));
        Assert.Equal(Enumerable.Range(0, data.Timeline.Length).Select(i => data.Timeline[0].Start.AddDays(i)),
            data.Timeline.Select(day => day.Start));
        Assert.Contains(data.Timeline, day => day.Count == 0);
    }

    [Fact]
    public async Task Refreshed_rates_are_normalized_and_reloaded_from_sqlite()
    {
        using var store = new TestStore();
        using var services = store.Open();
        await services.MigrateStoreAsync();
        var fetched = new DateTimeOffset(2026, 12, 7, 9, 0, 0, TimeSpan.Zero);
        var rates = CbrRateSource.Parse("""
            {"Date":"2026-12-05T11:30:00+03:00","Valute":{
               "USD":{"Nominal":1,"Value":83.37},"EUR":{"Nominal":1,"Value":91.6},
               "CNY":{"Nominal":1,"Value":12.43},"GBP":{"Nominal":1,"Value":108.2},
               "JPY":{"Nominal":100,"Value":55.0}}}
            """, fetched);
        await services.GetRequiredService<ICurrencyRates>().SaveAsync(rates, default);
        var display = services.GetRequiredService<DisplayCurrency>();
        await display.LoadAsync();
        Assert.True(display.IsLive);
        Assert.Equal(fetched, display.FetchedAt);
        Assert.Equal(new DateOnly(2026, 12, 5), display.RateDate);
        Assert.Equal(new Money(55m, Currency.Rub), display.Convert(new Money(100m, Currency.Jpy)));
    }

    [Fact]
    public async Task Upgrading_the_original_database_keeps_a_user_created_customer()
    {
        using var store = new TestStore();
        using var services = store.Open();
        var factory = services.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using (var context = await factory.CreateDbContextAsync())
            await context.GetService<IMigrator>().MigrateAsync("InitialCreate");

        var customer = await services.GetRequiredService<CustomerService>()
            .SaveAsync(null, "Покупатель до обновления", "existing@example.test", "");
        Assert.True(customer.IsSuccess);
        await services.MigrateStoreAsync();
        var restored = await services.GetRequiredService<ICustomersQuery>().FindAsync(customer.Value);
        Assert.Equal("existing@example.test", restored?.Email);
        Assert.Equal(60, (await services.GetRequiredService<IProductsQuery>().ListAsync()).Count);
        Assert.Equal(30, (await services.GetRequiredService<IOrdersQuery>().ListAsync()).Count);
    }

    private sealed class TestStore : IDisposable
    {
        private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("electronics-store-");
        public string DirectoryPath => _directory.FullName;

        public ServiceProvider Open()
            => new ServiceCollection()
                .AddStore(options =>
                {
                    options.DataDirectory = _directory.FullName;
                    options.SettingsDirectory = _directory.FullName;
                })
                .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        public void Dispose()
        {
            using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = Path.Combine(_directory.FullName, "store.db"),
            }.ToString());
            SqliteConnection.ClearPool(connection);
            _directory.Delete(recursive: true);
        }
    }
}
