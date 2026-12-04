using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.LoreRecords.Exceptions;
using Domain.Creatures;
using Domain.LoreRecords;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.LoreRecords.Commands;

public sealed record CreateLoreRecordCommand
    : IRequest<Either<LoreRecordException, LoreRecord>>
{
    public required Guid CreatureId { get; init; }

    public required string AuthorName { get; init; }

    public required string Content { get; init; }
}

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
        var creatureId = new CreatureId(request.CreatureId);

        try
        {
            var creature = await repository.GetCreatureByIdAsync(
                creatureId,
                cancellationToken);

            return await creature
                .Match<Task<Either<LoreRecordException, LoreRecord>>>(
                    Some: _ => CreateAsync(
                        creatureId,
                        request,
                        cancellationToken),
                    None: () => Task.FromResult(
                        Left<LoreRecordException, LoreRecord>(
                            new LoreRecordCreatureNotFoundException(
                                creatureId))));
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
                    creatureId,
                    LoreRecordId.Empty()));
        }
    }

    private async Task<Either<LoreRecordException, LoreRecord>> CreateAsync(
        CreatureId creatureId,
        CreateLoreRecordCommand request,
        CancellationToken cancellationToken)
    {
        var record = LoreRecord.New(
            LoreRecordId.New(),
            creatureId,
            request.AuthorName,
            request.Content);

        repository.Add(record);

        await repository.SaveChangesAsync(cancellationToken);

        return Right<LoreRecordException, LoreRecord>(record);
    }
}