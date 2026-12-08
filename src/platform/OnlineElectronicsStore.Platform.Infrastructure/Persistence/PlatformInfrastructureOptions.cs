namespace OnlineElectronicsStore.Platform.Infrastructure.Persistence;

public sealed class PlatformInfrastructureOptions
{
    public string DataDirectory { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OnlineElectronicsStore");

    public string SettingsDirectory { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OnlineElectronicsStore");

    public string DatabaseFileName { get; set; } = "store.db";

    public string ImagesDirectory => Path.Combine(DataDirectory, "Images");
    public string LogsDirectory => Path.Combine(DataDirectory, "Logs");
    public string DatabasePath => Path.Combine(DataDirectory, DatabaseFileName);
    public string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");
}
