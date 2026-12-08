using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Catalog.Domain;

public sealed class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string NormalizedName { get; set; } = "";
}

public sealed class Product
{
    public ProductId Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Description { get; set; } = "";
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public decimal Price { get; set; }
    public Currency Currency { get; set; }
    public double Rating { get; set; }
    public int Stock { get; set; }
    public DateOnly Released { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public string? ImagePath { get; set; }
    public string? SourceUrl { get; set; }
}
