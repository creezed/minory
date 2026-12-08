namespace OnlineElectronicsStore.Platform;

/// <summary>Точка доступа ко времени: сервисы не вызывают DateTimeOffset.Now напрямую.</summary>
public interface IClock
{
    DateTimeOffset Now { get; }
}
