using Application.Common.Interfaces.Queries;
using Domain.Categories;
using Domain.Creatures;
using Domain.Realms;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class CreatureQueries(ApplicationDbContext context) : ICreatureQueries
{
    public async Task<IReadOnlyList<Creature>> GetAllAsync(
        string? search,
        CategoryId? categoryId,
        RealmId? realmId,
        bool? isMagical,
        CancellationToken cancellationToken)
    {
        var query = context.Creatures
            .AsNoTracking()
            .Include(x => x.Realm)
            .Include(x => x.Categories)
            .ThenInclude(x => x.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Title, pattern) ||
                EF.Functions.ILike(x.Description, pattern));
        }

        if (categoryId is not null)
        {
            query = query.Where(x => x.Categories.Any(c => c.CategoryId == categoryId));
        }

        if (realmId is not null)
        {
            query = query.Where(x => x.RealmId == realmId);
        }

        if (isMagical.HasValue)
        {
            query = query.Where(x => x.Attributes.IsMagical == isMagical.Value);
        }

        return await query
            .OrderBy(x => x.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Creature>> GetByIdAsync(
        CreatureId id,
        CancellationToken cancellationToken)
    {
        var creature = await context.Creatures
            .AsNoTracking()
            .Include(x => x.Realm)
            .Include(x => x.Categories)
            .ThenInclude(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return creature ?? Option<Creature>.None;
    }
}