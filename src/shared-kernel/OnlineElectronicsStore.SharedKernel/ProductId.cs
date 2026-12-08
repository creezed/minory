namespace OnlineElectronicsStore.SharedKernel;

/// <summary>Идентификатор товара. Живёт в Shared Kernel, потому что им пользуются Catalog (владелец) и Orders (ссылка).</summary>
public readonly record struct ProductId(Guid Value)
{
    public static ProductId New() => new(Guid.NewGuid());
    public static ProductId Empty => default;

    public bool IsEmpty => Value == Guid.Empty;

    public override string ToString() => $"product:{Value:N}";
}
