using Domain.Creatures;
using Domain.LoreRecords;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface ILoreRecordRepository
{
    Task<Option<Creature>> GetCreatureByIdAsync(
        CreatureId creatureId,
        CancellationToken cancellationToken);

    Task<Option<LoreRecord>> GetByIdAsync(
        CreatureId creatureId,
        LoreRecordId recordId,
        CancellationToken cancellationToken);

    void Add(LoreRecord record);

    void Remove(LoreRecord record);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}