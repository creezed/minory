using OnlineElectronicsStore.SharedKernel;
using Xunit;

namespace OnlineElectronicsStore.Tests.Domain;

public class MoneyTests
{
    [Fact]
    public void Addition_of_same_currency_sums_amounts()
    {
        var result = new Money(100.50m, Currency.Rub) + new Money(49.50m, Currency.Rub);

        Assert.Equal(150.00m, result.Amount);
        Assert.Equal(Currency.Rub, result.Code);
    }

    [Fact]
    public void Addition_of_different_currencies_throws()
    {
        var left = new Money(100m, Currency.Rub);
        var right = new Money(1m, Currency.Usd);

        Assert.Throws<InvalidOperationException>(() => left + right);
    }

    [Fact]
    public void Amount_is_rounded_to_two_decimal_places()
    {
        var money = new Money(10.999m, Currency.Rub);

        Assert.Equal(11.00m, money.Amount);
    }
}
