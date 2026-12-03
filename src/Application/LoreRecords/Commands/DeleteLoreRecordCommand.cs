using Application.Common.Interfaces.Repositories;
using Application.LoreRecords.Exceptions;
using Domain.Creatures;
using Domain.LoreRecords;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
using Unit = LanguageExt.Unit;

namespace Application.LoreRecords.Commands;

public sealed record DeleteLoreRecordCommand(
    CreatureId CreatureId,
    LoreRecordId RecordId)
    : IRequest<Either<LoreRecordException, Unit>>;

public sealed class DeleteLoreRecordCommandHandler(
    ILoreRecordRepository repository)
    : IRequestHandler<
        DeleteLoreRecordCommand,
        Either<LoreRecordException, Unit>>
{
    public async Task<Either<LoreRecordException, Unit>> Handle(
        DeleteLoreRecordCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var record = await repository.GetByIdAsync(
                request.CreatureId,
                request.RecordId,
                cancellationToken);

            return await record
                .Match<Task<Either<LoreRecordException, Unit>>>(
                    Some: existingRecord => DeleteAsync(
                        existingRecord,
                        cancellationToken),
                    None: () => Task.FromResult(
                        Left<LoreRecordException, Unit>(
                            new LoreRecordNotFoundException(
                                request.CreatureId,
                                request.RecordId))));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<LoreRecordException, Unit>(
                new LoreRecordUnhandledException(exception));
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