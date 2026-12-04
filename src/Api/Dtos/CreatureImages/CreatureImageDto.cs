using Domain.CreatureImages;

namespace Api.Dtos.CreatureImages;

public sealed record CreatureImageDto(
    Guid Id,
    Guid CreatureId,
    string OriginalName,
    string StoragePath)
{
    public static CreatureImageDto FromDomainModel(CreatureImage image)
        => new(
            image.Id.Value,
            image.CreatureId.Value,
            image.OriginalName,
            image.GetStoragePath());
}