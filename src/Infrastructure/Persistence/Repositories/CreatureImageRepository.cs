using Application.Common.Interfaces.Repositories;
using Domain.CreatureImages;
using Domain.Creatures;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class CreatureImageRepository(ApplicationDbContext context) : ICreatureImageRepository
{
    public async Task<Option<CreatureImage>> GetByIdAsync(
        CreatureId creatureId,
        CreatureImageId imageId,
        CancellationToken cancellationToken)
    {
        var image = await context.CreatureImages
            .FirstOrDefaultAsync(
                x => x.CreatureId == creatureId && x.Id == imageId,
                cancellationToken);

        return image ?? Option<CreatureImage>.None;
    }

    public void Add(CreatureImage image)
        => context.CreatureImages.Add(image);

    public void Remove(CreatureImage image)
        => context.CreatureImages.Remove(image);

    public Task SaveChangesAsync(CancellationToken cancellationToken)
        => context.SaveChangesAsync(cancellationToken);
}