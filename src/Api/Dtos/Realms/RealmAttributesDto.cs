using Domain.Realms;

namespace Api.Dtos.Realms;

public sealed record RealmAttributesDto(
    string? Climate,
    int? MagicDensity,
    bool? IsAccessibleToHumans)
{
    public RealmAttributes ToDomainModel()
    {
        return RealmAttributes.New(
            Climate,
            MagicDensity,
            IsAccessibleToHumans);
    }

    public static RealmAttributesDto FromDomainModel(
        RealmAttributes attributes)
    {
        return new RealmAttributesDto(
            attributes.Climate,
            attributes.MagicDensity,
            attributes.IsAccessibleToHumans);
    }
}