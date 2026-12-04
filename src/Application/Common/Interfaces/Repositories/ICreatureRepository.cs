using Domain.Categories;
using Domain.Creatures;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface ICreatureRepository
{
    Task<Option<Creature>> GetByIdAsync(
        CreatureId id,
        CancellationToken cancellationToken);

    Task<Option<Creature>> GetByIdWithDetailsAsync(
        CreatureId id,
        CancellationToken cancellationToken);

    Task<Option<Creature>> GetByTitleAsync(
        string title,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<CategoryId>> GetExistingCategoryIdsAsync(
        IReadOnlyCollection<CategoryId> categoryIds,
        CancellationToken cancellationToken);

    void Add(Creature creature);

    void AddCategories(IEnumerable<CreatureCategory> categories);

    void RemoveCategories(IEnumerable<CreatureCategory> categories);

    void Remove(Creature creature);

    Task<IDbTransaction> BeginTransactionAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}