using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.CreatureImages.Exceptions;
using Domain.CreatureImages;
using Domain.Creatures;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
using Unit = LanguageExt.Unit;

namespace Application.CreatureImages.Commands;

public sealed record DeleteCreatureImageCommand : IRequest<Either<CreatureImageException, Unit>>
{
    public required Guid CreatureId { get; init; }
    public required Guid ImageId { get; init; }
}

public sealed class DeleteCreatureImageCommandHandler(
    ICreatureImageRepository creatureImageRepository,
    IFileStorageService fileStorageService,
    IWriteFailureHandler writeFailureHandler)
    : IRequestHandler<DeleteCreatureImageCommand, Either<CreatureImageException, Unit>>
{
    public async Task<Either<CreatureImageException, Unit>> Handle(
        DeleteCreatureImageCommand request,
        CancellationToken cancellationToken)
    {
        var creatureId = new CreatureId(request.CreatureId);
        var imageId = new CreatureImageId(request.ImageId);

        try
        {
            var imageOption = await creatureImageRepository.GetByIdAsync(
                creatureId,
                imageId,
                cancellationToken);

            return await imageOption.MatchAsync(
                Some: image => DeleteAsync(image, cancellationToken),
                None: () => Left<CreatureImageException, Unit>(
                    new CreatureImageNotFoundException(creatureId, imageId)));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<CreatureImageException, Unit>(
                writeFailureHandler.ForCreatureImage(exception, creatureId, imageId));
        }
    }

    private async Task<Either<CreatureImageException, Unit>> DeleteAsync(
        CreatureImage image,
        CancellationToken cancellationToken)
    {
        creatureImageRepository.Remove(image);
        await creatureImageRepository.SaveChangesAsync(cancellationToken);

        await fileStorageService.DeleteAsync(
            image.GetStoragePath(),
            cancellationToken);

        return Right<CreatureImageException, Unit>(Unit.Default);
    }
}