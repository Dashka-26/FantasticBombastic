using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.LoreRecords.Exceptions;
using Domain.Creatures;
using Domain.LoreRecords;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.LoreRecords.Commands;

public sealed record CreateLoreRecordCommand(
    CreatureId CreatureId,
    string AuthorName,
    string Content)
    : IRequest<Either<LoreRecordException, LoreRecord>>;

public sealed class CreateLoreRecordCommandHandler(
    ILoreRecordRepository repository,
    IWriteFailureHandler failureHandler)
    : IRequestHandler<
        CreateLoreRecordCommand,
        Either<LoreRecordException, LoreRecord>>
{
    public async Task<Either<LoreRecordException, LoreRecord>> Handle(
        CreateLoreRecordCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var creature = await repository.GetCreatureByIdAsync(
                request.CreatureId,
                cancellationToken);

            return await creature
                .Match<Task<Either<LoreRecordException, LoreRecord>>>(
                    Some: _ => CreateAsync(request, cancellationToken),
                    None: () => Task.FromResult(
                        Left<LoreRecordException, LoreRecord>(
                            new LoreRecordCreatureNotFoundException(
                                request.CreatureId))));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<LoreRecordException, LoreRecord>(
                failureHandler.ForLoreRecord(
                    exception,
                    request.CreatureId,
                    LoreRecordId.Empty()));
        }
    }

    private async Task<Either<LoreRecordException, LoreRecord>> CreateAsync(
        CreateLoreRecordCommand request,
        CancellationToken cancellationToken)
    {
        var record = LoreRecord.New(
            LoreRecordId.New(),
            request.CreatureId,
            request.AuthorName,
            request.Content);

        repository.Add(record);

        await repository.SaveChangesAsync(cancellationToken);

        return Right<LoreRecordException, LoreRecord>(record);
    }
}