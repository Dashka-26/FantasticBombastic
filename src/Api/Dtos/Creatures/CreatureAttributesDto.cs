using Domain.Creatures;

namespace Api.Dtos.Creatures;

public sealed record CreatureAttributesDto(
    int? DangerLevel,
    int? AverageLifespanYears,
    decimal? WeightKg,
    bool? IsMagical,
    string? HabitatNotes)
{
    public static CreatureAttributesDto FromDomainModel(CreatureAttributes attributes)
        => new(
            attributes.DangerLevel,
            attributes.AverageLifespanYears,
            attributes.WeightKg,
            attributes.IsMagical,
            attributes.HabitatNotes);

    public CreatureAttributes ToDomainModel()
        => new()
        {
            DangerLevel = DangerLevel,
            AverageLifespanYears = AverageLifespanYears,
            WeightKg = WeightKg,
            IsMagical = IsMagical,
            HabitatNotes = HabitatNotes
        };
}