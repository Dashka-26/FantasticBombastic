namespace Domain.CreatureImages;

public record CreatureImageId(Guid Value)
{
    public static CreatureImageId Empty() => new(Guid.Empty);
    public static CreatureImageId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}