using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.LoreRecords.Exceptions;
using Domain.Creatures;
using Domain.LoreRecords;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
using Unit = LanguageExt.Unit;

namespace Application.LoreRecords.Commands;

public sealed record DeleteLoreRecordCommand
    : IRequest<Either<LoreRecordException, Unit>>
{
    public required Guid CreatureId { get; init; }

    public required Guid RecordId { get; init; }
}

public sealed class DeleteLoreRecordCommandHandler(
    ILoreRecordRepository repository,
    IWriteFailureHandler failureHandler)
    : IRequestHandler<
        DeleteLoreRecordCommand,
        Either<LoreRecordException, Unit>>
{
    public async Task<Either<LoreRecordException, Unit>> Handle(
        DeleteLoreRecordCommand request,
        CancellationToken cancellationToken)
    {
        var creatureId = new CreatureId(request.CreatureId);
        var recordId = new LoreRecordId(request.RecordId);

        try
        {
            var record = await repository.GetByIdAsync(
                creatureId,
                recordId,
                cancellationToken);

            return await record
                .Match<Task<Either<LoreRecordException, Unit>>>(
                    Some: existingRecord => DeleteAsync(
                        existingRecord,
                        cancellationToken),
                    None: () => Task.FromResult(
                        Left<LoreRecordException, Unit>(
                            new LoreRecordNotFoundException(
                                creatureId,
                                recordId))));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<LoreRecordException, Unit>(
                failureHandler.ForLoreRecord(
                    exception,
                    creatureId,
                    recordId));
        }
    }

    private async Task<Either<LoreRecordException, Unit>> DeleteAsync(
        LoreRecord record,
        CancellationToken cancellationToken)
    {
        repository.Remove(record);

        await repository.SaveChangesAsync(cancellationToken);

        return Right<LoreRecordException, Unit>(Unit.Default);
    }
}