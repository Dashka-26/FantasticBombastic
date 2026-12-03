using Application.Common.Interfaces.Repositories;
using Domain.Creatures;
using Domain.Realms;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class RealmRepository(ApplicationDbContext context)
    : IRealmRepository
{
    public async Task<Option<Realm>> GetByIdAsync(
        RealmId id,
        CancellationToken cancellationToken)
    {
        var realm = await context.Set<Realm>()
            .SingleOrDefaultAsync(
                realm => realm.Id == id,
                cancellationToken);

        return Optional(realm);
    }

    public async Task<Option<Realm>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken)
    {
        var realm = await context.Set<Realm>()
            .SingleOrDefaultAsync(
                realm => realm.Name == name,
                cancellationToken);

        return Optional(realm);
    }

    public Task<bool> HasCreaturesAsync(
        RealmId id,
        CancellationToken cancellationToken)
    {
        return context.Set<Creature>()
            .AnyAsync(
                creature => creature.RealmId == id,
                cancellationToken);
    }

    public void Add(Realm realm)
    {
        context.Set<Realm>().Add(realm);
    }

    public void Remove(Realm realm)
    {
        context.Set<Realm>().Remove(realm);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}