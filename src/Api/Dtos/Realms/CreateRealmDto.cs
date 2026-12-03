namespace Api.Dtos.Realms;

public sealed record CreateRealmDto(
    string Name,
    string Description,
    RealmAttributesDto? Attributes = null);