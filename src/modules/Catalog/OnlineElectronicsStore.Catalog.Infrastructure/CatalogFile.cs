using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.VisualBasic.FileIO;
using OnlineElectronicsStore.Catalog.Application;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Catalog.Infrastructure;

internal sealed class CatalogFile : ICatalogFile
{
    private static readonly CultureInfo Format = CultureInfo.InvariantCulture;
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    private static readonly string[] Header = ["sku", "name", "brand", "description", "category", "price",
        "currency", "rating", "stock", "released", "sourceUrl"];

    public Task<IReadOnlyList<TransferProduct?>> ReadAsync(string path, CancellationToken token)
        => Task.Run<IReadOnlyList<TransferProduct?>>(async () =>
        {
            if (IsJson(path))
            {
                await using var stream = File.OpenRead(path);
                using var document = await JsonDocument.ParseAsync(stream, cancellationToken: token);
                if (document.RootElement.ValueKind != JsonValueKind.Array)
                    throw new InvalidDataException("JSON должен содержать список товаров.");
                var products = new List<TransferProduct?>();
                foreach (var item in document.RootElement.EnumerateArray())
                {
                    token.ThrowIfCancellationRequested();
                    try { products.Add(item.Deserialize<TransferProduct>(Json)); }
                    catch (JsonException) { products.Add(null); }
                }
                return products;
            }

            using var parser = new TextFieldParser(path, Encoding.UTF8) { HasFieldsEnclosedInQuotes = true };
            parser.SetDelimiters(",");
            if (!(parser.ReadFields() ?? []).SequenceEqual(Header, StringComparer.OrdinalIgnoreCase))
                throw new InvalidDataException("Выберите CSV, экспортированный из каталога.");

            var rows = new List<TransferProduct?>();
            while (!parser.EndOfData)
            {
                token.ThrowIfCancellationRequested();
                try { rows.Add(Parse(parser.ReadFields())); }
                catch (MalformedLineException) { rows.Add(null); }
            }
            return rows;
        }, token);

    public async Task WriteAsync(string path, IReadOnlyList<TransferProduct> rows, CancellationToken token)
    {
        var stage = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (var stream = new FileStream(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, useAsync: true))
            {
                if (IsJson(path))
                    await JsonSerializer.SerializeAsync(stream, rows, Json, token);
                else
                {
                    await using var writer = new StreamWriter(stream, new UTF8Encoding(true), leaveOpen: true);
                    await writer.WriteLineAsync(string.Join(',', Header));
                    foreach (var row in rows)
                    {
                        token.ThrowIfCancellationRequested();
                        string[] fields = [row.Sku, row.Name, row.Brand, row.Description, row.Category,
                            row.Price.ToString(Format), row.Currency.ToString(), row.Rating.ToString(Format),
                            row.Stock.ToString(Format), row.Released.ToString("yyyy-MM-dd", Format), row.SourceUrl ?? ""];
                        await writer.WriteLineAsync(string.Join(',', fields.Select(Quote)).AsMemory(), token);
                    }
                }
            }
            token.ThrowIfCancellationRequested();
            File.Move(stage, path, overwrite: true);
        }
        finally { File.Delete(stage); }
    }

    private static bool IsJson(string path) => Path.GetExtension(path).Equals(".json", StringComparison.OrdinalIgnoreCase);
    private static string Quote(string field) => "\"" + field.Replace("\"", "\"\"") + "\"";

    private static TransferProduct? Parse(string[]? row)
    {
        if (row?.Length != Header.Length || !decimal.TryParse(row[5], NumberStyles.Number, Format, out var price) ||
            !Enum.TryParse<Currency>(row[6], true, out var currency) ||
            !double.TryParse(row[7], NumberStyles.Float, Format, out var rating) ||
            !int.TryParse(row[8], NumberStyles.Integer, Format, out var stock) ||
            !DateOnly.TryParseExact(row[9], "yyyy-MM-dd", Format, DateTimeStyles.None, out var released))
            return null;

        return new TransferProduct(row[0], row[1], row[2], row[3], row[4], price, currency, rating, stock,
            released, string.IsNullOrWhiteSpace(row[10]) ? null : row[10]);
    }
}
