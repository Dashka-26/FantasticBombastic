namespace Domain.Creatures;

public record CreatureAttributes
{
    public int? DangerLevel { get; init; }
    public int? AverageLifespanYears { get; init; }
    public decimal? WeightKg { get; init; }
    public bool? IsMagical { get; init; }
    public string? HabitatNotes { get; init; }

    public static CreatureAttributes Empty() => new();
}