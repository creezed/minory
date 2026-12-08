using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OnlineElectronicsStore.BuildingBlocks.Domain;
using OnlineElectronicsStore.Catalog.Application;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Catalog.Domain;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Catalog.Infrastructure;

internal sealed class CatalogModel : IModelBuilderContributor
{
    internal static readonly string[] Names =
        ["Ноутбуки", "Смартфоны", "Мониторы", "Наушники", "Камеры", "Планшеты", "Клавиатуры", "Роутеры", "Накопители", "Колонки"];

    internal static string ImageName(int index) => $"catalog-{index + 1:d2}.png";
    private static Guid SeedId(int prefix, int sequence) => new($"{prefix}0000000-0000-0000-0000-{sequence:D12}");

    public void Contribute(ModelBuilder model)
    {
        var categories = model.Entity<Category>();
        categories.ToTable("Categories");
        categories.HasIndex(category => category.NormalizedName).IsUnique();

        var products = model.Entity<Product>();
        products.ToTable("Products");
        products.HasKey(product => product.Id);
        products.Property(product => product.Id).HasConversion(id => id.Value, value => new ProductId(value)).ValueGeneratedNever();
        products.HasIndex(product => product.Sku).IsUnique();
        products.HasIndex(product => product.SourceUrl).IsUnique();
        products.HasOne(product => product.Category).WithMany().HasForeignKey(product => product.CategoryId).OnDelete(DeleteBehavior.Restrict);

        string[] brands = ["Aster", "Nord", "Vector", "Orion", "Lumen", "Vega"];
        string[] series = ["Book", "Phone", "View", "Sound", "Frame", "Tab", "Key", "Link", "Drive", "Audio"];
        decimal[] basePrices = [42890, 23700, 15290, 3290, 24990, 19200, 3800, 4400, 6300, 5400];
        for (var category = 0; category < Names.Length; category++)
        {
            var categoryId = SeedId(2, category + 1);
            categories.HasData(new Category { Id = categoryId, Name = Names[category], NormalizedName = Names[category].ToUpperInvariant() });
            for (var variant = 0; variant < brands.Length; variant++)
            {
                var number = category * brands.Length + variant + 1;
                products.HasData(new
                {
                    Id = new ProductId(SeedId(3, number)),
                    Sku = $"DEMO-{number:D3}",
                    Name = $"{brands[variant]} {series[category]} {variant + 1:D2}",
                    Brand = brands[variant],
                    Description = $"Учебная модель. Категория «{Names[category]}», серия {series[category]}.",
                    CategoryId = categoryId,
                    Price = decimal.Round(basePrices[category] * (1m + variant * 0.075m), 2),
                    Currency = Currency.Rub,
                    Rating = (38 + (number % 13)) / 10d,
                    Stock = (number * 7) % 35,
                    Released = new DateOnly(2024 + variant % 2, category + 1, 3 + variant),
                    UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    ImagePath = ImageName(category),
                });
            }
        }
    }
}

internal sealed class CatalogRepository(IDbContextFactory<AppDbContext> factory) : ICatalogRepository
{
    public Task<IReadOnlyList<ProductInfo>> ListAsync(CancellationToken cancellationToken)
        => ReadAsync<IReadOnlyList<ProductInfo>>(async db => await db.Set<Product>().AsNoTracking()
            .OrderBy(p => p.Name).Select(p => new ProductInfo(p.Id, p.Category.Name,
                new ProductInput(p.Sku, p.Name, p.Brand, p.Description, p.CategoryId, p.Price, p.Currency, p.Rating,
                    p.Stock, p.Released, p.ImagePath, p.SourceUrl))).ToListAsync(cancellationToken), cancellationToken);

    public Task<IReadOnlyList<CategoryInfo>> CategoriesAsync(CancellationToken token)
        => ReadAsync<IReadOnlyList<CategoryInfo>>(async db => await db.Set<Category>().AsNoTracking().OrderBy(c => c.Name)
            .Select(c => new CategoryInfo(c.Id, c.Name)).ToListAsync(token), token);

    public Task<Result> SaveAsync(ProductId id, bool create, ProductInput input, DateTimeOffset updatedAt, CancellationToken token)
        => WriteAsync(async db =>
        {
            var product = create ? new Product { Id = id } : await db.Set<Product>().FindAsync([id], token);
            if (product is null)
                return Result.Failure(Error.NotFound("Товар уже удалён."));

            if (!await db.Set<Category>().AnyAsync(c => c.Id == input.CategoryId, token))
                return Result.Failure(Error.Validation("Категория уже удалена."));

            product.Sku = input.Sku;
            product.Name = input.Name;
            product.Brand = input.Brand;
            product.Description = input.Description;
            product.CategoryId = input.CategoryId;
            product.Price = new Money(input.Price, input.Currency).Amount;
            product.Currency = input.Currency;
            product.Rating = input.Rating;
            product.Stock = input.Stock;
            product.Released = input.Released;
            product.UpdatedAt = updatedAt;
            product.ImagePath = input.ImagePath;
            product.SourceUrl = input.SourceUrl;
            if (create)
                db.Add(product);
            return Result.Success();
        }, "Артикул или источник товара уже используется.", "Категория уже удалена.", token);

    public Task<Result> DeleteAsync(ProductId id, CancellationToken token)
        => WriteAsync(async db =>
        {
            var product = await db.Set<Product>().FindAsync([id], token);
            if (product is null)
                return Result.Failure(Error.NotFound("Товар уже удалён."));
            db.Remove(product);
            return Result.Success();
        }, "Товар уже используется.", "Товар входит в заказ.", token);

    public Task<Result> SaveCategoryAsync(Guid id, bool create, string name, CancellationToken token)
        => WriteAsync(async db =>
        {
            var category = create ? new Category { Id = id } : await db.Set<Category>().FindAsync([id], token);
            if (category is null)
                return Result.Failure(Error.NotFound("Категория уже удалена."));
            category.Name = name;
            category.NormalizedName = name.ToUpperInvariant();
            if (create)
                db.Add(category);
            return Result.Success();
        }, "Категория с таким названием уже есть.", "Категория уже используется.", token);

    public Task<Result> DeleteCategoryAsync(Guid id, CancellationToken token)
        => WriteAsync(async db =>
        {
            var category = await db.Set<Category>().FindAsync([id], token);
            if (category is null)
                return Result.Failure(Error.NotFound("Категория уже удалена."));
            db.Remove(category);
            return Result.Success();
        }, "Категория уже используется.", "Сначала перенесите товары в другую категорию.", token);

    private Task<Result> WriteAsync(Func<AppDbContext, Task<Result>> change, string duplicate, string reference, CancellationToken token)
        => ReadAsync(async db =>
        {
            try
            {
                var result = await change(db);
                if (result.IsSuccess)
                    await db.SaveChangesAsync(token);
                return result;
            }
            catch (DbUpdateConcurrencyException) { return Result.Failure(Error.Conflict("Запись изменилась. Обновите список.")); }
            catch (DbUpdateException e) when (e.InnerException is SqliteException { SqliteExtendedErrorCode: 1555 or 2067 })
            { return Result.Failure(Error.Conflict(duplicate)); }
            catch (DbUpdateException e) when (e.InnerException is SqliteException { SqliteExtendedErrorCode: 787 or 1811 })
            { return Result.Failure(Error.Conflict(reference)); }
        }, token);

    private Task<T> ReadAsync<T>(Func<AppDbContext, Task<T>> work, CancellationToken token)
        => Task.Run(async () =>
        {
            await using var db = await factory.CreateDbContextAsync(token);
            return await work(db);
        }, token);
}
