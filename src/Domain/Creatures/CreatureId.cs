namespace Domain.Creatures;

public record CreatureId(Guid Value)
{
    public static CreatureId Empty() => new(Guid.Empty);
    public static CreatureId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}