using Domain.Creatures;
using Domain.LoreRecords;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface ILoreRecordQueries
{
    Task<Option<IReadOnlyList<LoreRecord>>> GetByCreatureIdAsync(
        CreatureId creatureId,
        CancellationToken cancellationToken);
}