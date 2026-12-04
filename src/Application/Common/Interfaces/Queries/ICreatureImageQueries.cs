using Domain.CreatureImages;
using Domain.Creatures;

namespace Application.Common.Interfaces.Queries;

public interface ICreatureImageQueries
{
    Task<IReadOnlyList<CreatureImage>> GetByCreatureIdAsync(
        CreatureId creatureId,
        CancellationToken cancellationToken);
}