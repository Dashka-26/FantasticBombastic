using Domain.Creatures;
using Domain.LoreRecords;

namespace Application.Common.Interfaces.Queries;

public interface ILoreRecordQueries
{
    Task<IReadOnlyList<LoreRecord>> GetByCreatureIdAsync(
        CreatureId creatureId,
        CancellationToken cancellationToken);
}