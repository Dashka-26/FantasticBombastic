using Domain.Creatures;

namespace Api.Dtos.Creatures;

public sealed record CreatureCategoryDto(Guid Id, string Name);

public sealed record CreatureRealmDto(Guid Id, string Name);

public sealed record CreatureDto(
    Guid Id,
    string Title,
    string Description,
    CreatureRealmDto? Realm,
    IReadOnlyList<CreatureCategoryDto> Categories,
    CreatureAttributesDto Attributes,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static CreatureDto FromDomainModel(Creature creature)
    {
        var realm = creature.Realm is not null
            ? new CreatureRealmDto(creature.Realm.Id.Value, creature.Realm.Name)
            : null;

        var categories = creature.Categories
            .Select(cc => new CreatureCategoryDto(
                cc.CategoryId.Value,
                cc.Category?.Name ?? string.Empty))
            .ToList();

        return new CreatureDto(
            creature.Id.Value,
            creature.Title,
            creature.Description,
            realm,
            categories,
            CreatureAttributesDto.FromDomainModel(creature.Attributes),
            creature.CreatedAt,
            creature.UpdatedAt);
    }
}