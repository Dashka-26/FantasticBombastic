using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Creatures.Exceptions;
using Domain.Creatures;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
using Unit = LanguageExt.Unit;

namespace Application.Creatures.Commands;

public sealed record DeleteCreatureCommand : IRequest<Either<CreatureException, Unit>>
{
    public required Guid Id { get; init; }
}

public sealed class DeleteCreatureCommandHandler(
    ICreatureRepository creatureRepository,
    IWriteFailureHandler writeFailureHandler)
    : IRequestHandler<DeleteCreatureCommand, Either<CreatureException, Unit>>
{
    public async Task<Either<CreatureException, Unit>> Handle(
        DeleteCreatureCommand request,
        CancellationToken cancellationToken)
    {
        var creatureId = new CreatureId(request.Id);

        try
        {
            var creatureOption = await creatureRepository.GetByIdAsync(
                creatureId,
                cancellationToken);

            return await creatureOption.Match<Task<Either<CreatureException, Unit>>>(
                Some: creature => DeleteAsync(creature, cancellationToken),
                None: () => Task.FromResult(
                    Left<CreatureException, Unit>(
                        new CreatureNotFoundException(creatureId))));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<CreatureException, Unit>(
                writeFailureHandler.ForCreature(exception, creatureId));
        }
    }

    private async Task<Either<CreatureException, Unit>> DeleteAsync(
        Creature creature,
        CancellationToken cancellationToken)
    {
        creatureRepository.Remove(creature);
        await creatureRepository.SaveChangesAsync(cancellationToken);

        return Right<CreatureException, Unit>(Unit.Default);
    }
}