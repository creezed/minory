namespace OnlineElectronicsStore.Platform;

/// <summary>Файловое хранилище приложения: папки базы, изображений и журнала в %LocalAppData%.</summary>
public interface IFileStorage
{
    /// <summary>Копирует выбранное изображение в папку приложения и возвращает сохранённый относительный путь.</summary>
    Task<string> CopyImageToAppFolderAsync(string sourcePath, CancellationToken cancellationToken = default);

    /// <summary>Разворачивает или обновляет встроенное изображение в папке приложения.</summary>
    Task<string> ExtractEmbeddedImageAsync(string resourceName, string fileName, CancellationToken cancellationToken = default);

    /// <summary>Преобразует сохранённый в базе путь в абсолютный путь файла на диске.</summary>
    string ResolvePath(string storedPath);
}
