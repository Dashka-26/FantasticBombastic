using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Realms.Exceptions;
using Domain.Realms;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Realms.Commands;

public sealed record UpdateRealmCommand
    : IRequest<Either<RealmException, Realm>>
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public required string Description { get; init; }

    public RealmAttributes? Attributes { get; init; }
}

public sealed class UpdateRealmCommandHandler(
    IRealmRepository repository,
    IWriteFailureHandler failureHandler)
    : IRequestHandler<UpdateRealmCommand, Either<RealmException, Realm>>
{
    public async Task<Either<RealmException, Realm>> Handle(
        UpdateRealmCommand request,
        CancellationToken cancellationToken)
    {
        var realmId = new RealmId(request.Id);

        try
        {
            var realm = await repository.GetByIdAsync(
                realmId,
                cancellationToken);

            return await realm
                .Match<Task<Either<RealmException, Realm>>>(
                    Some: existingRealm => UpdateAsync(
                        existingRealm,
                        request,
                        cancellationToken),
                    None: () => Task.FromResult(
                        Left<RealmException, Realm>(
                            new RealmNotFoundException(realmId))));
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
                    realmId,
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
                                new RealmAlreadyExistsException(request.Name))),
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