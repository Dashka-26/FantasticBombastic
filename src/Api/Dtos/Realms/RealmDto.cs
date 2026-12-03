using Domain.Realms;

namespace Api.Dtos.Realms;

public sealed record RealmDto(
    Guid Id,
    string Name,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    RealmAttributesDto Attributes)
{
    public static RealmDto FromDomainModel(Realm realm)
    {
        return new RealmDto(
            realm.Id.Value,
            realm.Name,
            realm.Description,
            realm.CreatedAt,
            realm.UpdatedAt,
            RealmAttributesDto.FromDomainModel(realm.Attributes));
    }
}