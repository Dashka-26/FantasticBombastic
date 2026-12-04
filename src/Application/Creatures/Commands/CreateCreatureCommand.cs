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

public sealed record CreateCreatureCommand : IRequest<Either<CreatureException, Creature>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required Guid RealmId { get; init; }
    public required IReadOnlyList<Guid> CategoryIds { get; init; }
    public CreatureAttributes? Attributes { get; init; }
}

public sealed class CreateCreatureCommandHandler(
    ICreatureRepository creatureRepository,
    IRealmRepository realmRepository,
    INotificationService notificationService,
    IWriteFailureHandler writeFailureHandler)
    : IRequestHandler<CreateCreatureCommand, Either<CreatureException, Creature>>
{
    public async Task<Either<CreatureException, Creature>> Handle(
        CreateCreatureCommand request,
        CancellationToken cancellationToken)
    {
        var realmId = new RealmId(request.RealmId);

        try
        {
            var existingByTitle = await creatureRepository.GetByTitleAsync(
                request.Title,
                cancellationToken);

            return await existingByTitle.MatchAsync(
                Some: _ => Left<CreatureException, Creature>(
                    new CreatureAlreadyExistsException(request.Title)),
                None: () => CheckRealmAndCreateAsync(request, realmId, cancellationToken));
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return Left<CreatureException, Creature>(
                writeFailureHandler.ForCreature(
                    exception,
                    CreatureId.Empty(),
                    request.Title,
                    realmId));
        }
    }

    private async Task<Either<CreatureException, Creature>> CheckRealmAndCreateAsync(
        CreateCreatureCommand request,
        RealmId realmId,
        CancellationToken cancellationToken)
    {
        var realm = await realmRepository.GetByIdAsync(realmId, cancellationToken);

        return await realm.MatchAsync(
            Some: _ => CheckCategoriesAndCreateAsync(request, realmId, cancellationToken),
            None: () => Left<CreatureException, Creature>(
                new CreatureRealmNotFoundException(realmId)));
    }

    private async Task<Either<CreatureException, Creature>> CheckCategoriesAndCreateAsync(
        CreateCreatureCommand request,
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
            SaveAndNotifyAsync(request, realmId, distinctCategoryIds, cancellationToken));
    }

    private async Task<Either<CreatureException, Creature>> SaveAndNotifyAsync(
        CreateCreatureCommand request,
        RealmId realmId,
        IReadOnlyList<CategoryId> distinctCategoryIds,
        CancellationToken cancellationToken)
    {
        var creature = Creature.New(
            CreatureId.New(),
            request.Title,
            request.Description,
            realmId,
            request.Attributes);

        var categoryLinks = distinctCategoryIds
            .Select(categoryId => CreatureCategory.New(creature.Id, categoryId))
            .ToList();

        creatureRepository.Add(creature);
        creatureRepository.AddCategories(categoryLinks);
        await creatureRepository.SaveChangesAsync(cancellationToken);

        var createdOption = await creatureRepository.GetByIdWithDetailsAsync(
            creature.Id,
            cancellationToken);

        var createdCreature = createdOption.Match(
            Some: c => c,
            None: () => creature);

        await notificationService.SendCreatureCreatedNotificationAsync(
            createdCreature,
            cancellationToken);

        return Right<CreatureException, Creature>(createdCreature);
    }
}