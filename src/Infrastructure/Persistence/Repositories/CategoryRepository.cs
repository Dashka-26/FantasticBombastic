using Application.Common.Interfaces.Repositories;
using Domain.Categories;
using Domain.Creatures;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(ApplicationDbContext context)
    : ICategoryRepository
{
    public async Task<Option<Category>> GetByIdAsync(
        CategoryId id,
        CancellationToken cancellationToken)
    {
        var category = await context.Set<Category>()
            .SingleOrDefaultAsync(
                category => category.Id == id,
                cancellationToken);

        return Optional(category);
    }

    public async Task<Option<Category>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken)
    {
        var category = await context.Set<Category>()
            .SingleOrDefaultAsync(
                category => category.Name == name,
                cancellationToken);

        return Optional(category);
    }

    public Task<bool> HasCreaturesAsync(
        CategoryId id,
        CancellationToken cancellationToken)
    {
        return context.Set<CreatureCategory>()
            .AnyAsync(
                link => link.CategoryId == id,
                cancellationToken);
    }

    public void Add(Category category)
    {
        context.Set<Category>().Add(category);
    }

    public void Remove(Category category)
    {
        context.Set<Category>().Remove(category);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}