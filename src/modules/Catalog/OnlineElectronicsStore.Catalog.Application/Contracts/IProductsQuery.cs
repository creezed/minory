using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Catalog.Application.Contracts;

public sealed record CategoryInfo(Guid Id, string Name);

public sealed record ProductInput(string Sku, string Name, string Brand, string Description, Guid CategoryId,
    decimal Price, Currency Currency, double Rating, int Stock, DateOnly Released, string? ImagePath = null, string? SourceUrl = null);

public sealed record ProductInfo(ProductId Id, string Category, ProductInput Details)
{
    public Money Price => new(Details.Price, Details.Currency);
}

public interface IProductsQuery
{
    Task<IReadOnlyList<ProductInfo>> ListAsync(CancellationToken cancellationToken = default);
}
