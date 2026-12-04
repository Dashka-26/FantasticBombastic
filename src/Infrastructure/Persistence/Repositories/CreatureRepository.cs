using Application.Common.Interfaces.Repositories;
using Domain.Categories;
using Domain.Creatures;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class CreatureRepository(ApplicationDbContext context) : ICreatureRepository
{
    public async Task<Option<Creature>> GetByIdAsync(
        CreatureId id,
        CancellationToken cancellationToken)
    {
        var creature = await context.Creatures
            .Include(x => x.Categories)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return creature ?? Option<Creature>.None;
    }

    public async Task<Option<Creature>> GetByIdWithDetailsAsync(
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

    public async Task<Option<Creature>> GetByTitleAsync(
        string title,
        CancellationToken cancellationToken)
    {
        var creature = await context.Creatures
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);

        return creature ?? Option<Creature>.None;
    }

    public async Task<IReadOnlyList<CategoryId>> GetExistingCategoryIdsAsync(
        IReadOnlyCollection<CategoryId> categoryIds,
        CancellationToken cancellationToken)
    {
        return await context.Categories
            .AsNoTracking()
            .Where(x => categoryIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public void Add(Creature creature)
        => context.Creatures.Add(creature);

    public void AddCategories(IEnumerable<CreatureCategory> categories)
        => context.CreatureCategories.AddRange(categories);

    public void RemoveCategories(IEnumerable<CreatureCategory> categories)
        => context.CreatureCategories.RemoveRange(categories);

    public void Remove(Creature creature)
        => context.Creatures.Remove(creature);

    public async Task<IDbTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        return new EfDbTransaction(transaction);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
        => context.SaveChangesAsync(cancellationToken);
}