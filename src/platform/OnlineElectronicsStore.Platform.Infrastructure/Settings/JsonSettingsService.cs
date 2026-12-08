using System.Text.Json;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;

namespace OnlineElectronicsStore.Platform.Infrastructure.Settings;

public sealed class JsonSettingsService(PlatformInfrastructureOptions options, IAppLogger logger) : ISettingsService
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };
    private readonly SemaphoreSlim _access = new(1, 1);

    public AppSettings Current { get; private set; } = new();

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        await _access.WaitAsync(cancellationToken);
        try
        {
            await using var stream = new FileStream(options.SettingsPath, FileMode.Open, FileAccess.Read, FileShare.Read,
                bufferSize: 4096, useAsync: true);
            Current = await JsonSerializer.DeserializeAsync<AppSettings>(stream, SerializerOptions, cancellationToken) ?? new();
        }
        catch (FileNotFoundException) { }
        catch (DirectoryNotFoundException) { }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            await Task.Run(() => logger.Error("Не удалось прочитать настройки.", exception), cancellationToken);
        }
        finally
        {
            _access.Release();
        }
    }

    public async Task UpdateAsync(Func<AppSettings, AppSettings> update, CancellationToken cancellationToken = default)
    {
        await _access.WaitAsync(cancellationToken);
        try
        {
            var settings = update(Current);
            await Task.Run(async () =>
            {
                Directory.CreateDirectory(options.SettingsDirectory);
                var stagingPath = $"{options.SettingsPath}.{Guid.NewGuid():N}.tmp";
                try
                {
                    await File.WriteAllTextAsync(stagingPath, JsonSerializer.Serialize(settings, SerializerOptions), cancellationToken);
                    File.Move(stagingPath, options.SettingsPath, overwrite: true);
                }
                finally
                {
                    File.Delete(stagingPath);
                }
            }, cancellationToken);
            Current = settings;
        }
        finally
        {
            _access.Release();
        }
    }
}
