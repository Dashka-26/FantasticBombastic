using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Realms.Exceptions;
using Domain.Realms;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Realms.Commands;

public sealed record UpdateRealmCommand(
    RealmId Id,
    string Name,
    string Description,
    RealmAttributes? Attributes = null)
    : IRequest<Either<RealmException, Realm>>;

public sealed class UpdateRealmCommandHandler(
    IRealmRepository repository,
    IWriteFailureHandler failureHandler)
    : IRequestHandler<UpdateRealmCommand, Either<RealmException, Realm>>
{
    public async Task<Either<RealmException, Realm>> Handle(
        UpdateRealmCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var realm = await repository.GetByIdAsync(
                request.Id,
                cancellationToken);

            return await realm
                .Match<Task<Either<RealmException, Realm>>>(
                    Some: existingRealm => UpdateAsync(
                        existingRealm,
                        request,
                        cancellationToken),
                    None: () => Task.FromResult(
                        Left<RealmException, Realm>(
                            new RealmNotFoundException(request.Id))));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<RealmException, Realm>(
                failureHandler.ForRealm(
                    exception,
                    request.Id,
                    request.Name));
        }
    }

    private async Task<Either<RealmException, Realm>> UpdateAsync(
        Realm realm,
        UpdateRealmCommand request,
        CancellationToken cancellationToken)
    {
        var realmWithName = await repository.GetByNameAsync(
            request.Name,
            cancellationToken);

        return await realmWithName
            .Match<Task<Either<RealmException, Realm>>>(
                Some: existingRealm =>
                    existingRealm.Id == realm.Id
                        ? SaveAsync(realm, request, cancellationToken)
                        : Task.FromResult(
                            Left<RealmException, Realm>(
                                new RealmAlreadyExistsException(
                                    request.Name))),
                None: () => SaveAsync(
                    realm,
                    request,
                    cancellationToken));
    }

    private async Task<Either<RealmException, Realm>> SaveAsync(
        Realm realm,
        UpdateRealmCommand request,
        CancellationToken cancellationToken)
    {
        realm.UpdateDetails(
            request.Name,
            request.Description,
            request.Attributes);

        await repository.SaveChangesAsync(cancellationToken);

        return Right<RealmException, Realm>(realm);
    }
}