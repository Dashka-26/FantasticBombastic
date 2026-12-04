using Application.Common.Interfaces.Queries;
using Domain.Creatures;
using Domain.LoreRecords;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class LoreRecordQueries(ApplicationDbContext context)
    : ILoreRecordQueries
{
    public async Task<IReadOnlyList<LoreRecord>> GetByCreatureIdAsync(
        CreatureId creatureId,
        CancellationToken cancellationToken)
    {
        return await context.Set<LoreRecord>()
            .AsNoTracking()
            .Where(record => record.CreatureId == creatureId)
            .OrderByDescending(record => record.RecordedAt)
            .ThenBy(record => record.AuthorName)
            .ToListAsync(cancellationToken);
    }
}