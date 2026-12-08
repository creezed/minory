using System.Security.Cryptography;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;

namespace OnlineElectronicsStore.Platform.Infrastructure.Files;

public sealed class LocalFileStorage(PlatformInfrastructureOptions options) : IFileStorage
{
    public Task<string> CopyImageToAppFolderAsync(string sourcePath, CancellationToken cancellationToken = default)
        => Task.Run(async () =>
        {
            var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(sourcePath)}";
            await using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
            await CopyAsync(source, fileName, cancellationToken);
            return fileName;
        }, cancellationToken);

    public async Task<string> ExtractEmbeddedImageAsync(string resourceName, string fileName, CancellationToken cancellationToken = default)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            await using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream is null)
                continue;

            if (!await IsCurrentAsync(stream, ResolvePath(fileName), cancellationToken))
                await CopyAsync(stream, fileName, cancellationToken, overwrite: true);
            return fileName;
        }

        throw new FileNotFoundException($"Встроенный ресурс не найден: {resourceName}");
    }

    private static async Task<bool> IsCurrentAsync(Stream embedded, string target, CancellationToken token)
    {
        try
        {
            await using var existing = new FileStream(target, FileMode.Open, FileAccess.Read,
                FileShare.Read | FileShare.Delete, 4096, useAsync: true);
            if (existing.Length != embedded.Length)
                return false;

            var originalHash = await SHA256.HashDataAsync(embedded, token);
            embedded.Position = 0;
            var existingHash = await SHA256.HashDataAsync(existing, token);
            return originalHash.AsSpan().SequenceEqual(existingHash);
        }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }
    }

    private async Task CopyAsync(Stream source, string fileName, CancellationToken token, bool overwrite = false)
    {
        Directory.CreateDirectory(options.ImagesDirectory);
        var target = ResolvePath(fileName);
        var stage = $"{target}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (var stream = new FileStream(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, useAsync: true))
                await source.CopyToAsync(stream, token);
            token.ThrowIfCancellationRequested();
            File.Move(stage, target, overwrite);
        }
        finally { File.Delete(stage); }
    }

    public string ResolvePath(string storedPath)
        => Path.IsPathRooted(storedPath) ? storedPath : Path.Combine(options.ImagesDirectory, storedPath);
}
