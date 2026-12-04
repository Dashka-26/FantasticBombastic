using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Realms.Exceptions;
using Domain.Realms;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
using Unit = LanguageExt.Unit;

namespace Application.Realms.Commands;

public sealed record DeleteRealmCommand
    : IRequest<Either<RealmException, Unit>>
{
    public required Guid Id { get; init; }
}

public sealed class DeleteRealmCommandHandler(
    IRealmRepository repository,
    IWriteFailureHandler failureHandler)
    : IRequestHandler<DeleteRealmCommand, Either<RealmException, Unit>>
{
    public async Task<Either<RealmException, Unit>> Handle(
        DeleteRealmCommand request,
        CancellationToken cancellationToken)
    {
        var realmId = new RealmId(request.Id);

        try
        {
            var realm = await repository.GetByIdAsync(
                realmId,
                cancellationToken);

            return await realm
                .Match<Task<Either<RealmException, Unit>>>(
                    Some: existingRealm => DeleteAsync(
                        existingRealm,
                        cancellationToken),
                    None: () => Task.FromResult(
                        Left<RealmException, Unit>(
                            new RealmNotFoundException(realmId))));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<RealmException, Unit>(
                failureHandler.ForRealm(exception, realmId));
        }
    }

    private async Task<Either<RealmException, Unit>> DeleteAsync(
        Realm realm,
        CancellationToken cancellationToken)
    {
        var hasCreatures = await repository.HasCreaturesAsync(
            realm.Id,
            cancellationToken);

        if (hasCreatures)
        {
            return Left<RealmException, Unit>(
                new RealmHasCreaturesException(realm.Id));
        }

        repository.Remove(realm);

        await repository.SaveChangesAsync(cancellationToken);

        return Right<RealmException, Unit>(Unit.Default);
    }
}