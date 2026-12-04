using Application.Common.Interfaces.Repositories;
using Domain.Creatures;
using Domain.LoreRecords;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class LoreRecordRepository(ApplicationDbContext context)
    : ILoreRecordRepository
{
    public async Task<Option<Creature>> GetCreatureByIdAsync(
        CreatureId creatureId,
        CancellationToken cancellationToken)
    {
        var creature = await context.Set<Creature>()
            .AsNoTracking()
            .SingleOrDefaultAsync(
                creature => creature.Id == creatureId,
                cancellationToken);

        return Optional(creature);
    }

    public async Task<Option<LoreRecord>> GetByIdAsync(
        CreatureId creatureId,
        LoreRecordId recordId,
        CancellationToken cancellationToken)
    {
        var record = await context.Set<LoreRecord>()
            .SingleOrDefaultAsync(
                record =>
                    record.Id == recordId &&
                    record.CreatureId == creatureId,
                cancellationToken);

        return Optional(record);
    }

    public void Add(LoreRecord record)
    {
        context.Set<LoreRecord>().Add(record);
    }

    public void Remove(LoreRecord record)
    {
        context.Set<LoreRecord>().Remove(record);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}