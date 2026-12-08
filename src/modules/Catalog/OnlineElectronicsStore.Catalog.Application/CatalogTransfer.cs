using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Catalog.Application;

internal sealed record TransferProduct(string Sku, string Name, string Brand, string Description, string Category,
    decimal Price, Currency Currency, double Rating, int Stock, DateOnly Released, string? SourceUrl = null);

internal interface ICatalogFile
{
    Task<IReadOnlyList<TransferProduct?>> ReadAsync(string path, CancellationToken token);
    Task WriteAsync(string path, IReadOnlyList<TransferProduct> rows, CancellationToken token);
}

internal interface ICatalogSource
{
    Task<IReadOnlyList<TransferProduct?>> ReadAsync(IProgress<OperationProgress> progress, CancellationToken token);
}

internal sealed record ImportSummary(int Added, int Skipped, int Invalid, bool Cancelled = false)
{
    internal string Message => $"{(Cancelled ? "Отменено. " : "")}Добавлено {Added}, пропущено {Skipped}, ошибок {Invalid}.";
}

internal sealed class CatalogTransfer(CatalogService service, ICatalogFile files, ICatalogSource source)
{
    internal async Task<ImportSummary> ImportAsync(string path, IProgress<OperationProgress> progress, CancellationToken token)
        => await SaveAsync(await files.ReadAsync(path, token), false, progress, token);

    internal async Task<ImportSummary> ScrapeAsync(IProgress<OperationProgress> progress, CancellationToken token)
        => await SaveAsync(await source.ReadAsync(progress, token), true, progress, token);

    internal Task ExportAsync(string path, IReadOnlyList<ProductInfo> products, CancellationToken token)
        => files.WriteAsync(path, products.Select(p => new TransferProduct(p.Details.Sku, p.Details.Name,
            p.Details.Brand, p.Details.Description, p.Category, p.Details.Price, p.Details.Currency,
            p.Details.Rating, p.Details.Stock, p.Details.Released, p.Details.SourceUrl)).ToArray(), token);

    private async Task<ImportSummary> SaveAsync(IReadOnlyList<TransferProduct?> rows, bool createCategories,
        IProgress<OperationProgress> progress, CancellationToken token)
    {
        var added = 0;
        var skipped = 0;
        var invalid = 0;
        var categories = (await service.CategoriesAsync(token)).ToDictionary(c => c.Name, c => c.Id, StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var row in rows)
            {
                token.ThrowIfCancellationRequested();
                if (row is null || string.IsNullOrWhiteSpace(row.Category))
                    invalid++;
                else
                {
                    if (createCategories && !categories.ContainsKey(row.Category))
                    {
                        await service.SaveCategoryAsync(null, row.Category, token);
                        categories = (await service.CategoriesAsync(token)).ToDictionary(c => c.Name, c => c.Id, StringComparer.OrdinalIgnoreCase);
                    }

                    if (!categories.TryGetValue(row.Category.Trim(), out var category))
                        invalid++;
                    else
                    {
                        var input = new ProductInput(row.Sku, row.Name, row.Brand, row.Description,
                            category, row.Price, row.Currency, row.Rating, row.Stock, row.Released, SourceUrl: row.SourceUrl);
                        var result = await service.SaveAsync(null, input, token: token);
                        if (result.IsSuccess)
                            added++;
                        else if (result.Error?.Code == "conflict")
                            skipped++;
                        else
                            invalid++;
                    }
                }
                progress.Report(OperationProgress.Step(added + skipped + invalid, rows.Count, "Запись товаров"));
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return new ImportSummary(added, skipped, invalid, true);
        }
        return new ImportSummary(added, skipped, invalid);
    }
}
