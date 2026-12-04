using Domain.CreatureImages;
using Domain.Creatures;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface ICreatureImageRepository
{
    Task<Option<CreatureImage>> GetByIdAsync(
        CreatureId creatureId,
        CreatureImageId imageId,
        CancellationToken cancellationToken);

    void Add(CreatureImage image);

    void Remove(CreatureImage image);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}