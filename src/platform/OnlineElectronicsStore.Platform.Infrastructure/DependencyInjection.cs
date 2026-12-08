using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Platform.Infrastructure.Files;
using OnlineElectronicsStore.Platform.Infrastructure.Logging;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;
using OnlineElectronicsStore.Platform.Infrastructure.Settings;
using OnlineElectronicsStore.Platform.Infrastructure.Time;

namespace OnlineElectronicsStore.Platform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPlatformInfrastructure(
        this IServiceCollection services,
        Action<PlatformInfrastructureOptions>? configure = null)
    {
        var options = new PlatformInfrastructureOptions();
        configure?.Invoke(options);
        var connectionString = new SqliteConnectionStringBuilder { DataSource = options.DatabasePath }.ToString();

        services.AddSingleton(options);
        services.AddSingleton<IAppLogger, FileAppLogger>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<ISettingsService, JsonSettingsService>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddSingleton<ITableReport, ExcelReport>();
        services.AddSingleton(_ =>
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("OnlineElectronicsStore/1.0");
            return client;
        });
        services.AddDbContextFactory<AppDbContext>(opt => opt.UseSqlite(connectionString));

        return services;
    }

    public static Task MigrateStoreAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
        => Task.Run(async () =>
        {
            var options = services.GetRequiredService<PlatformInfrastructureOptions>();
            Directory.CreateDirectory(options.DataDirectory);
            var factory = services.GetRequiredService<IDbContextFactory<AppDbContext>>();
            await using var context = await factory.CreateDbContextAsync(cancellationToken);
            await context.Database.MigrateAsync(cancellationToken);
        }, cancellationToken);
}
