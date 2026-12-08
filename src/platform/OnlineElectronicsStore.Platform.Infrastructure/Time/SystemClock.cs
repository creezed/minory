using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore.Platform.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.Now;
}
