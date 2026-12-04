using Application.Common.Interfaces.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class FileStorageService(IOptions<StorageSettings> options) : IFileStorageService
{
    private readonly string _basePath = options.Value.BasePath;

    public async Task UploadAsync(
        string path,
        Stream content,
        CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(_basePath, path);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var fileStream = new FileStream(
            fullPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await content.CopyToAsync(fileStream, cancellationToken);
    }

    public Task DeleteAsync(
        string path,
        CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(_basePath, path);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}