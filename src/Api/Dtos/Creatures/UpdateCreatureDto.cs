namespace Api.Dtos.Creatures;

public sealed record UpdateCreatureDto(
    Guid Id,
    string Title,
    string Description,
    Guid RealmId,
    IReadOnlyList<Guid> CategoryIds,
    CreatureAttributesDto? Attributes);