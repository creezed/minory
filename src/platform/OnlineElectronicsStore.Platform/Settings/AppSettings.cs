namespace OnlineElectronicsStore.Platform;

public sealed record AppSettings
{
    public string Theme { get; init; } = "Light";
    public string DisplayCurrency { get; init; } = "Rub";
    public string ExportFolder { get; init; } = string.Empty;
    public bool AutoRefreshRates { get; init; }
    public int AutoRefreshIntervalMinutes { get; init; } = 5;
}
