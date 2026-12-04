using Application.Common.Interfaces.Queries;
using Domain.Realms;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class RealmQueries(ApplicationDbContext context)
    : IRealmQueries
{
    public async Task<IReadOnlyList<Realm>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await context.Set<Realm>()
            .AsNoTracking()
            .OrderBy(realm => realm.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Realm>> GetByIdAsync(
        RealmId id,
        CancellationToken cancellationToken)
    {
        var realm = await context.Set<Realm>()
            .AsNoTracking()
            .SingleOrDefaultAsync(
                realm => realm.Id == id,
                cancellationToken);

        return Optional(realm);
    }
}