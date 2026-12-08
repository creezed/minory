using Microsoft.EntityFrameworkCore;
using OnlineElectronicsStore.Exchange.Application;
using OnlineElectronicsStore.Exchange.Domain;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Exchange.Infrastructure;

internal sealed class ExchangeModel : IModelBuilderContributor
{
    public void Contribute(ModelBuilder modelBuilder)
    {
        var rates = modelBuilder.Entity<CurrencyRate>();
        rates.ToTable("CurrencyRates");
        rates.HasKey(rate => rate.Currency);
        rates.Property(rate => rate.Currency).HasConversion<string>().HasMaxLength(3);

        var snapshot = new DateOnly(2026, 1, 1);
        rates.HasData(
            new CurrencyRate(Currency.Rub, 1m, snapshot),
            new CurrencyRate(Currency.Usd, 80m, snapshot),
            new CurrencyRate(Currency.Eur, 94m, snapshot),
            new CurrencyRate(Currency.Cny, 11m, snapshot),
            new CurrencyRate(Currency.Gbp, 108m, snapshot),
            new CurrencyRate(Currency.Jpy, 0.52m, snapshot));
    }
}

internal sealed class CurrencyRateRepository(IDbContextFactory<AppDbContext> contextFactory) : ICurrencyRates
{
    public Task<IReadOnlyList<CurrencyRate>> ListAsync(CancellationToken cancellationToken)
        => Task.Run<IReadOnlyList<CurrencyRate>>(async () =>
        {
            await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
            return await context.Set<CurrencyRate>().AsNoTracking().ToListAsync(cancellationToken);
        }, cancellationToken);

    public Task SaveAsync(IReadOnlyList<CurrencyRate> rates, CancellationToken cancellationToken)
        => Task.Run(async () =>
        {
            await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            await context.Set<CurrencyRate>().ExecuteDeleteAsync(cancellationToken);
            context.AddRange(rates);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }, cancellationToken);
}
