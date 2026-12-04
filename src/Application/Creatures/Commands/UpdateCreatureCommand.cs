using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Creatures.Exceptions;
using Domain.Categories;
using Domain.Creatures;
using Domain.Realms;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
using Unit = LanguageExt.Unit;

namespace Application.Creatures.Commands;

public sealed record UpdateCreatureCommand : IRequest<Either<CreatureException, Creature>>
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required Guid RealmId { get; init; }
    public required IReadOnlyList<Guid> CategoryIds { get; init; }
    public CreatureAttributes? Attributes { get; init; }
}

public sealed class UpdateCreatureCommandHandler(
    ICreatureRepository creatureRepository,
    IRealmRepository realmRepository,
    IWriteFailureHandler writeFailureHandler)
    : IRequestHandler<UpdateCreatureCommand, Either<CreatureException, Creature>>
{
    public async Task<Either<CreatureException, Creature>> Handle(
        UpdateCreatureCommand request,
        CancellationToken cancellationToken)
    {
        var creatureId = new CreatureId(request.Id);
        var realmId = new RealmId(request.RealmId);

        await using var transaction = await creatureRepository.BeginTransactionAsync(cancellationToken);

        try
        {
            var creatureOption = await creatureRepository.GetByIdAsync(
                creatureId,
                cancellationToken);

            var result = await creatureOption.MatchAsync(
                Some: creature => CheckTitleAndUpdateAsync(creature, request, realmId, cancellationToken),
                None: () => Left<CreatureException, Creature>(
                    new CreatureNotFoundException(creatureId)));

            await result.MatchAsync(
                async _ =>
                {
                    await transaction.CommitAsync(cancellationToken);
                    return Unit.Default;
                },
                async _ =>
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Unit.Default;
                });
            
            return result;
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            return Left<CreatureException, Creature>(
                writeFailureHandler.ForCreature(
                    exception,
                    creatureId,
                    request.Title,
                    realmId));
        }
    }

    private async Task<Either<CreatureException, Creature>> CheckTitleAndUpdateAsync(
        Creature creature,
        UpdateCreatureCommand request,
        RealmId realmId,
        CancellationToken cancellationToken)
    {
        var existingByTitle = await creatureRepository.GetByTitleAsync(
            request.Title,
            cancellationToken);

        var titleCheck = existingByTitle.Match(
            Some: found => found.Id == creature.Id
                ? Right<CreatureException, Unit>(Unit.Default)
                : Left<CreatureException, Unit>(new CreatureAlreadyExistsException(request.Title)),
            None: () => Right<CreatureException, Unit>(Unit.Default));

        return await titleCheck.BindAsync(_ =>
            CheckRealmAndUpdateAsync(creature, request, realmId, cancellationToken));
    }

    private async Task<Either<CreatureException, Creature>> CheckRealmAndUpdateAsync(
        Creature creature,
        UpdateCreatureCommand request,
        RealmId realmId,
        CancellationToken cancellationToken)
    {
        var realm = await realmRepository.GetByIdAsync(realmId, cancellationToken);

        return await realm.MatchAsync(
            Some: _ => SyncCategoriesAndSaveAsync(creature, request, realmId, cancellationToken),
            None: () => Left<CreatureException, Creature>(
                new CreatureRealmNotFoundException(realmId)));
    }

    private async Task<Either<CreatureException, Creature>> SyncCategoriesAndSaveAsync(
        Creature creature,
        UpdateCreatureCommand request,
        RealmId realmId,
        CancellationToken cancellationToken)
    {
        var distinctCategoryIds = request.CategoryIds
            .Select(id => new CategoryId(id))
            .Distinct()
            .ToList();

        var existingCategoryIds = await creatureRepository.GetExistingCategoryIdsAsync(
            distinctCategoryIds,
            cancellationToken);

        var missingCategoryIds = distinctCategoryIds
            .Except(existingCategoryIds)
            .ToList();

        var categoriesCheck = missingCategoryIds.Count > 0
            ? Left<CreatureException, Unit>(new CreatureCategoriesNotFoundException(missingCategoryIds))
            : Right<CreatureException, Unit>(Unit.Default);

        return await categoriesCheck.BindAsync(_ =>
            ApplyUpdateAndSaveAsync(creature, request, realmId, distinctCategoryIds, cancellationToken));
    }

    private async Task<Either<CreatureException, Creature>> ApplyUpdateAndSaveAsync(
        Creature creature,
        UpdateCreatureCommand request,
        RealmId realmId,
        IReadOnlyList<CategoryId> distinctCategoryIds,
        CancellationToken cancellationToken)
    {
        creature.UpdateDetails(
            request.Title,
            request.Description,
            realmId,
            request.Attributes);

        var linksToRemove = creature.Categories
            .Where(cc => !distinctCategoryIds.Contains(cc.CategoryId))
            .ToList();

        var existingLinkIds = creature.Categories
            .Select(cc => cc.CategoryId)
            .ToHashSet();

        var linksToAdd = distinctCategoryIds
            .Where(id => !existingLinkIds.Contains(id))
            .Select(id => CreatureCategory.New(creature.Id, id))
            .ToList();

        creatureRepository.RemoveCategories(linksToRemove);
        creatureRepository.AddCategories(linksToAdd);

        await creatureRepository.SaveChangesAsync(cancellationToken);

        var updatedOption = await creatureRepository.GetByIdWithDetailsAsync(
            creature.Id,
            cancellationToken);

        var updatedCreature = updatedOption.Match(
            Some: c => c,
            None: () => creature);

        return Right<CreatureException, Creature>(updatedCreature);
    }
}