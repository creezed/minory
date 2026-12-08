using Microsoft.EntityFrameworkCore;

namespace OnlineElectronicsStore.Platform.Infrastructure.Persistence;

/// <summary>
/// Единственный контекст приложения. Схему собирает из вкладов модулей (IModelBuilderContributor),
/// миграции лежат здесь же.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IEnumerable<IModelBuilderContributor> contributors)
    : DbContext(options)
{
    private readonly IModelBuilderContributor[] _contributors = contributors.ToArray();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var contributor in _contributors)
            contributor.Contribute(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }
}
