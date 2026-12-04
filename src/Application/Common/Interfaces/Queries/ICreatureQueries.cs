using Domain.Categories;
using Domain.Creatures;
using Domain.Realms;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface ICreatureQueries
{
    Task<IReadOnlyList<Creature>> GetAllAsync(
        string? search,
        CategoryId? categoryId,
        RealmId? realmId,
        bool? isMagical,
        CancellationToken cancellationToken);

    Task<Option<Creature>> GetByIdAsync(
        CreatureId id,
        CancellationToken cancellationToken);
}