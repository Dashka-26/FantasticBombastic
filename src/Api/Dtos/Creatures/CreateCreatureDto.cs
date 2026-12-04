namespace Api.Dtos.Creatures;

public sealed record CreateCreatureDto(
    string Title,
    string Description,
    Guid RealmId,
    IReadOnlyList<Guid> CategoryIds,
    CreatureAttributesDto? Attributes);