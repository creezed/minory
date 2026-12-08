using System.Net;
using OnlineElectronicsStore.Catalog.Infrastructure;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;
using Xunit;

namespace OnlineElectronicsStore.Tests.Integration;

public sealed class WebCatalogTests
{
    [Fact]
    public async Task Scraper_follows_category_and_pagination_and_deduplicates_products()
    {
        const string root = "/test-sites/e-commerce/static";
        var first = Card("41", "Aster &amp; Nord", "16.25");
        var handler = new MockPages(new Dictionary<string, string>
        {
            [root] = $"<a aria-label='Navigation category' href='{root}/computers'>Компьютеры</a>",
            [$"{root}/computers"] = $"<a aria-label='Navigation subcategory' href='{root}/computers/laptops'>Ноутбуки</a>{first}",
            [$"{root}/computers/laptops"] = $"{first}<a rel='next' href='{root}/computers/laptops?page=2'>Дальше</a>",
            [$"{root}/computers/laptops?page=2"] = $"{first}{Card("42", "Другой", "20.75")}",
        });
        using var client = new HttpClient(handler);
        var source = new WebCatalogSource(client, new TestClock());
        var products = await source.ReadAsync(new Progress<OperationProgress>(), default);
        Assert.Equal(4, handler.Requests);
        Assert.Equal(2, products.Count);
        Assert.Equal("Aster & Nord", products[0]?.Name);
        Assert.Equal("Ноутбуки", products[0]?.Category);
        Assert.Equal(16.25m, products[0]?.Price);
        Assert.Equal(Currency.Usd, products[0]?.Currency);
    }

    private static string Card(string id, string name, string price) => $"""
        <div itemscope itemtype="https://schema.org/Product">
          <a itemprop="name" href="/test-sites/e-commerce/static/product/{id}" title="{name}">{name}</a>
          <span itemprop="price">${price}</span>
          <p itemprop="description">Учебная модель</p><p data-rating="4"></p>
        </div>
        """;

    private sealed class TestClock : IClock
    {
        public DateTimeOffset Now { get; } = new(2026, 12, 7, 0, 0, 0, TimeSpan.Zero);
    }

    private sealed class MockPages(IReadOnlyDictionary<string, string> pages) : HttpMessageHandler
    {
        public int Requests { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(pages[request.RequestUri!.PathAndQuery]),
            });
        }
    }
}
