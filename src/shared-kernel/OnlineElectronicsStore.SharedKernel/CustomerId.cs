namespace OnlineElectronicsStore.SharedKernel;

/// <summary>Идентификатор покупателя. Живёт в Shared Kernel, потому что им пользуются Customers (владелец) и Orders (ссылка).</summary>
public readonly record struct CustomerId(Guid Value)
{
    public static CustomerId New() => new(Guid.NewGuid());
    public static CustomerId Empty => default;

    public bool IsEmpty => Value == Guid.Empty;

    public override string ToString() => $"customer:{Value:N}";
}
