using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Realms.Exceptions;
using Domain.Realms;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Realms.Commands;

public sealed record CreateRealmCommand
    : IRequest<Either<RealmException, Realm>>
{
    public required string Name { get; init; }

    public required string Description { get; init; }

    public RealmAttributes? Attributes { get; init; }
}

public sealed class CreateRealmCommandHandler(
    IRealmRepository repository,
    IWriteFailureHandler failureHandler)
    : IRequestHandler<CreateRealmCommand, Either<RealmException, Realm>>
{
    public async Task<Either<RealmException, Realm>> Handle(
        CreateRealmCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var existingRealm = await repository.GetByNameAsync(
                request.Name,
                cancellationToken);

            return await existingRealm
                .Match<Task<Either<RealmException, Realm>>>(
                    Some: _ => Task.FromResult(
                        Left<RealmException, Realm>(
                            new RealmAlreadyExistsException(request.Name))),
                    None: async () =>
                    {
                        var realm = Realm.New(
                            RealmId.New(),
                            request.Name,
                            request.Description,
                            request.Attributes);

                        repository.Add(realm);

                        await repository.SaveChangesAsync(cancellationToken);

                        return Right<RealmException, Realm>(realm);
                    });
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
                    RealmId.Empty(),
                    request.Name));
        }
    }
}