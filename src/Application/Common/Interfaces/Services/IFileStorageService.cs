namespace Application.Common.Interfaces.Services;

public interface IFileStorageService
{
    Task UploadAsync(
        string path,
        Stream content,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        string path,
        CancellationToken cancellationToken);
}