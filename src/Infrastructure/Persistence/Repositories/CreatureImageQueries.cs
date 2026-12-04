using Application.Common.Interfaces.Queries;
using Domain.CreatureImages;
using Domain.Creatures;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class CreatureImageQueries(ApplicationDbContext context) : ICreatureImageQueries
{
    public async Task<IReadOnlyList<CreatureImage>> GetByCreatureIdAsync(
        CreatureId creatureId,
        CancellationToken cancellationToken)
    {
        return await context.CreatureImages
            .AsNoTracking()
            .Where(x => x.CreatureId == creatureId)
            .OrderBy(x => x.OriginalName)
            .ToListAsync(cancellationToken);
    }
}