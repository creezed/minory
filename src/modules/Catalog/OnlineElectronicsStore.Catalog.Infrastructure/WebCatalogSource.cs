using System.Globalization;
using HtmlAgilityPack;
using OnlineElectronicsStore.Catalog.Application;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Catalog.Infrastructure;

internal sealed class WebCatalogSource(HttpClient http, IClock clock) : ICatalogSource
{
    private static readonly Uri Root = new("https://webscraper.io/test-sites/e-commerce/static");

    public async Task<IReadOnlyList<TransferProduct?>> ReadAsync(IProgress<OperationProgress> progress, CancellationToken token)
    {
        var queue = new Queue<Uri>();
        queue.Enqueue(Root);
        var visited = new HashSet<Uri>();
        var products = new HashSet<string>();
        var result = new List<TransferProduct?>();
        while (queue.TryDequeue(out var page))
        {
            token.ThrowIfCancellationRequested();
            if (!visited.Add(page))
                continue;
            progress.Report(OperationProgress.Indeterminate($"Страниц загружено {visited.Count - 1}"));

            var document = new HtmlDocument();
            document.LoadHtml(await http.GetStringAsync(page, token));
            var nodes = document.DocumentNode;
            var parent = false;
            foreach (var link in nodes.SelectNodes("//a[@aria-label='Navigation category' or @aria-label='Navigation subcategory' or @rel='next']")?.AsEnumerable() ?? [])
            {
                if (TryUrl(page, link.GetAttributeValue("href", ""), out var next))
                {
                    parent |= next.AbsolutePath.StartsWith(page.AbsolutePath + "/", StringComparison.Ordinal);
                    queue.Enqueue(next);
                }
            }

            // Главная показывает случайные товары, разделы дают стабильную категорию.
            if (page.AbsolutePath == Root.AbsolutePath || parent)
                continue;
            var category = CategoryName(page);
            foreach (var card in nodes.SelectNodes("//div[@itemscope and contains(@itemtype,'schema.org/Product')]")?.AsEnumerable() ?? [])
            {
                var item = ParseCard(page, card, category, DateOnly.FromDateTime(clock.Now.DateTime));
                if (item is null || products.Add(item.SourceUrl!))
                    result.Add(item);
            }
        }

        if (result.Count == 0)
            throw new InvalidDataException("На учебном сайте не найдены карточки товаров. Возможно, разметка изменилась.");
        return result;
    }

    private static string CategoryName(Uri page) => page.AbsolutePath.Split('/')[^1] switch
    {
        "laptops" => "Ноутбуки", "tablets" => "Планшеты", "computers" => "Компьютеры",
        "phones" or "touch" => "Смартфоны", "cameras" => "Камеры", _ => "Веб-каталог",
    };

    internal static TransferProduct? ParseCard(Uri page, HtmlNode card, string category, DateOnly date)
    {
        var title = card.SelectSingleNode(".//a[@itemprop='name']");
        var name = HtmlEntity.DeEntitize(title?.GetAttributeValue("title", title.InnerText) ?? "").Trim();
        var price = card.SelectSingleNode(".//*[@itemprop='price']")?.InnerText.Trim().TrimStart('$');
        if (name.Length == 0 || !decimal.TryParse(price, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ||
            !TryUrl(page, title!.GetAttributeValue("href", ""), out var link) ||
            !link.AbsolutePath.StartsWith(Root.AbsolutePath + "/product/", StringComparison.Ordinal))
            return null;

        var description = HtmlEntity.DeEntitize(card.SelectSingleNode(".//*[@itemprop='description']")?.InnerText ?? "").Trim();
        double.TryParse(card.SelectSingleNode(".//*[@data-rating]")?.GetAttributeValue("data-rating", ""), CultureInfo.InvariantCulture, out var rating);
        return new($"WS-{link.Segments[^1]}", name, "", description, category, value, Currency.Usd,
            rating, 0, date, link.GetLeftPart(UriPartial.Path));
    }

    private static bool TryUrl(Uri origin, string path, out Uri url)
    {
        if (Uri.TryCreate(origin, path, out var parsed) && parsed.Scheme == Root.Scheme && parsed.Host == Root.Host &&
            parsed.Port == Root.Port && parsed.AbsolutePath.StartsWith(Root.AbsolutePath + "/", StringComparison.Ordinal))
        {
            url = new Uri(parsed.GetLeftPart(UriPartial.Query));
            return true;
        }
        url = null!;
        return false;
    }
}
