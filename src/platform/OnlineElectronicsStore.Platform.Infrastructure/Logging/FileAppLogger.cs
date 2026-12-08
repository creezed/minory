using System.Text;
using OnlineElectronicsStore.Platform;

using OnlineElectronicsStore.Platform.Infrastructure.Persistence;

namespace OnlineElectronicsStore.Platform.Infrastructure.Logging;

/// <summary>Журнал в текстовом файле: дата, время, уровень и описание. Потокобезопасный.</summary>
public sealed class FileAppLogger(PlatformInfrastructureOptions options) : IAppLogger
{
    private static readonly object Lock = new();

    public void Info(string message) => Write("INFO", message, exception: null);
    public void Warning(string message) => Write("WARN", message, exception: null);
    public void Error(string message, Exception? exception = null) => Write("ERROR", message, exception);

    private void Write(string level, string message, Exception? exception)
    {
        try
        {
            Directory.CreateDirectory(options.LogsDirectory);
            var line = new StringBuilder()
                .Append('[').Append(DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append("] ")
                .Append('[').Append(level).Append("] ")
                .Append(message);
            if (exception is not null)
                line.Append(" :: ").Append(exception.GetType().Name).Append(": ").Append(exception.Message);

            lock (Lock)
                File.AppendAllText(Path.Combine(options.LogsDirectory, $"app-{DateTimeOffset.Now:yyyy-MM-dd}.log"),
                    line.ToString() + Environment.NewLine, Encoding.UTF8);
        }
        catch
        {
            // Журнал не должен ронять приложение даже при сбое записи.
        }
    }
}
