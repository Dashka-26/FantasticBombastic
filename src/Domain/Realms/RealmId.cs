namespace Domain.Realms;

public record RealmId(Guid Value)
{
    public static RealmId Empty() => new(Guid.Empty);

    public static RealmId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}