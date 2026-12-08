namespace OnlineElectronicsStore.SharedKernel;

/// <summary>Денежная сумма: величина с валютой. Операции допустимы только между суммами в одной валюте.</summary>
public readonly record struct Money : IComparable<Money>
{
    public const int DecimalPlaces = 2;

    public Money(decimal amount, Currency code)
    {
        Amount = decimal.Round(amount, DecimalPlaces, MidpointRounding.ToEven);
        Code = code;
    }

    public decimal Amount { get; }
    public Currency Code { get; }

    public static Money Zero(Currency code) => new(0m, code);

    public static Money operator +(Money left, Money right) { EnsureSameCode(left, right); return new(left.Amount + right.Amount, left.Code); }
    public static Money operator -(Money left, Money right) { EnsureSameCode(left, right); return new(left.Amount - right.Amount, left.Code); }
    public static Money operator *(Money left, decimal factor) => new(left.Amount * factor, left.Code);

    public int CompareTo(Money other)
    {
        EnsureSameCode(this, other);
        return Amount.CompareTo(other.Amount);
    }

    public bool IsNegative => Amount < 0;

    private static void EnsureSameCode(Money left, Money right)
    {
        if (left.Code != right.Code)
            throw new InvalidOperationException($"Валюты не совпадают: {left.Code} и {right.Code}.");
    }

    public override string ToString() => $"{Amount:0.00} {Code}";
}
