using Application.Common.Interfaces.Queries;
using Domain.Categories;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace Infrastructure.Persistence.Repositories;

public sealed class CategoryQueries(ApplicationDbContext context)
    : ICategoryQueries
{
    public async Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await context.Set<Category>()
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Category>> GetByIdAsync(
        CategoryId id,
        CancellationToken cancellationToken)
    {
        var category = await context.Set<Category>()
            .AsNoTracking()
            .SingleOrDefaultAsync(
                category => category.Id == id,
                cancellationToken);

        return Optional(category);
    }
}