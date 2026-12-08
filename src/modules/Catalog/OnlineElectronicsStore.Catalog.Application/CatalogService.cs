using OnlineElectronicsStore.BuildingBlocks.Domain;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Exchange.Application.Contracts;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Catalog.Application;

internal interface ICatalogRepository : IProductsQuery
{
    Task<IReadOnlyList<CategoryInfo>> CategoriesAsync(CancellationToken token);
    Task<Result> SaveAsync(ProductId id, bool create, ProductInput input, DateTimeOffset updatedAt, CancellationToken token);
    Task<Result> DeleteAsync(ProductId id, CancellationToken token);
    Task<Result> SaveCategoryAsync(Guid id, bool create, string name, CancellationToken token);
    Task<Result> DeleteCategoryAsync(Guid id, CancellationToken token);
}

internal sealed class CatalogService(ICatalogRepository repository, IClock clock, IFileStorage files)
{
    public Task<IReadOnlyList<ProductInfo>> ProductsAsync(CancellationToken token = default) => repository.ListAsync(token);
    public Task<IReadOnlyList<CategoryInfo>> CategoriesAsync(CancellationToken token = default) => repository.CategoriesAsync(token);

    public async Task<Result<ProductId>> SaveAsync(ProductId? id, ProductInput input, string? image = null, CancellationToken token = default)
    {
        if (input is { Sku: null } or { Name: null } or { Brand: null } or { Description: null })
            return Result<ProductId>.Failure(Error.Validation("Заполните данные товара."));

        input = input with { Sku = input.Sku.Trim().ToUpperInvariant(), Name = input.Name.Trim(), Brand = input.Brand.Trim(),
            Description = input.Description.Trim() };
        if (input.Sku.Length is 0 or > 40 || input.Name.Length is 0 or > 160 || input.Brand.Length > 90 ||
            input.Description.Length > 2000 || input.CategoryId == Guid.Empty || !Enum.IsDefined(input.Currency) ||
            input.Price < 0.01m || input.Price > 1_000_000_000m || input.Stock < 0 ||
            !double.IsFinite(input.Rating) || input.Rating is < 0 or > 5 || input.Released == default)
            return Result<ProductId>.Failure(Error.Validation("Проверьте артикул, название, категорию, цену, остаток, дату и оценку от 0 до 5."));

        if (image is not null)
            input = input with { ImagePath = await files.CopyImageToAppFolderAsync(image, token) };
        var productId = id ?? ProductId.New();
        var result = await repository.SaveAsync(productId, id is null, input, clock.Now, token);
        return result.IsSuccess ? Result<ProductId>.Success(productId) : Result<ProductId>.Failure(result.Error!);
    }

    public Task<Result> DeleteAsync(ProductId id, CancellationToken token = default) => repository.DeleteAsync(id, token);

    public Task<Result> SaveCategoryAsync(Guid? id, string name, CancellationToken token = default)
    {
        name = name.Trim();
        return name.Length is 0 or > 80
            ? Task.FromResult(Result.Failure(Error.Validation("Введите название категории длиной до 80 символов.")))
            : repository.SaveCategoryAsync(id ?? Guid.NewGuid(), id is null, name, token);
    }

    public Task<Result> DeleteCategoryAsync(Guid id, CancellationToken token = default) => repository.DeleteCategoryAsync(id, token);

    public string? ImagePath(string? relativePath) => relativePath is null ? null : files.ResolvePath(relativePath);
}

internal sealed class CatalogPrices(IDisplayCurrency display)
{
    public Currency Currency => display.Current;
    public Money Convert(Money value) => display.Convert(value);
    public event EventHandler? Changed { add => display.Changed += value; remove => display.Changed -= value; }
}
