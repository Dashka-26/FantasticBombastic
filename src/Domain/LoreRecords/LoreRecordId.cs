namespace Domain.LoreRecords;

public record LoreRecordId(Guid Value)
{
    public static LoreRecordId Empty() => new(Guid.Empty);

    public static LoreRecordId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}   