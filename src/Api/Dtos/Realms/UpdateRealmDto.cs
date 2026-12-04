namespace Api.Dtos.Realms;

public sealed record UpdateRealmDto(
    Guid Id,
    string Name,
    string Description,
    RealmAttributesDto? Attributes = null);