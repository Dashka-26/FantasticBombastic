using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.CreatureImages.Exceptions;
using Domain.CreatureImages;
using Domain.Creatures;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.CreatureImages.Commands;

public sealed record UploadCreatureImageCommand : IRequest<Either<CreatureImageException, CreatureImage>>
{
    public required Guid CreatureId { get; init; }
    public required string FileName { get; init; }
    public required long FileSize { get; init; }
    public required Stream Content { get; init; }
}

public sealed class UploadCreatureImageCommandHandler(
    ICreatureRepository creatureRepository,
    ICreatureImageRepository creatureImageRepository,
    IFileStorageService fileStorageService,
    IWriteFailureHandler writeFailureHandler)
    : IRequestHandler<UploadCreatureImageCommand, Either<CreatureImageException, CreatureImage>>
{
    public async Task<Either<CreatureImageException, CreatureImage>> Handle(
        UploadCreatureImageCommand request,
        CancellationToken cancellationToken)
    {
        var creatureId = new CreatureId(request.CreatureId);
        var imageId = CreatureImageId.New();

        try
        {
            var creatureOption = await creatureRepository.GetByIdAsync(
                creatureId,
                cancellationToken);

            return await creatureOption.MatchAsync(
                Some: _ => SaveImageAsync(request, creatureId, imageId, cancellationToken),
                None: () => Left<CreatureImageException, CreatureImage>(
                    new CreatureImageCreatureNotFoundException(creatureId)));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<CreatureImageException, CreatureImage>(
                writeFailureHandler.ForCreatureImage(exception, creatureId, imageId));
        }
    }

    private async Task<Either<CreatureImageException, CreatureImage>> SaveImageAsync(
        UploadCreatureImageCommand request,
        CreatureId creatureId,
        CreatureImageId imageId,
        CancellationToken cancellationToken)
    {
        var image = CreatureImage.New(
            imageId,
            request.FileName,
            creatureId);

        creatureImageRepository.Add(image);
        await creatureImageRepository.SaveChangesAsync(cancellationToken);

        await fileStorageService.UploadAsync(
            image.GetStoragePath(),
            request.Content,
            cancellationToken);

        return Right<CreatureImageException, CreatureImage>(image);
    }
}