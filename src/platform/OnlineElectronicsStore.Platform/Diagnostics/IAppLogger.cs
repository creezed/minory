namespace OnlineElectronicsStore.Platform;

/// <summary>Журнал приложения. Реализация пишет в текстовый файл с датой, временем и описанием.</summary>
public interface IAppLogger
{
    void Info(string message);
    void Warning(string message);
    void Error(string message, Exception? exception = null);
}
