using Application.Common.Interfaces.Queries;
using Domain.Creatures;
using Domain.LoreRecords;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class LoreRecordQueries(ApplicationDbContext context)
    : ILoreRecordQueries
{
    public async Task<Option<IReadOnlyList<LoreRecord>>> GetByCreatureIdAsync(
        CreatureId creatureId,
        CancellationToken cancellationToken)
    {
        var creatureExists = await context.Set<Creature>()
            .AnyAsync(
                creature => creature.Id == creatureId,
                cancellationToken);

        if (!creatureExists)
        {
            return None;
        }

        var records = await context.Set<LoreRecord>()
            .AsNoTracking()
            .Where(record => record.CreatureId == creatureId)
            .OrderByDescending(record => record.RecordedAt)
            .ThenBy(record => record.AuthorName)
            .ToListAsync(cancellationToken);

        return Some<IReadOnlyList<LoreRecord>>(records);
    }
}