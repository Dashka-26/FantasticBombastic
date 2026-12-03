namespace Domain.Realms;
using Domain.Creatures;

public class Realm
{
    private readonly List<Creature> _creatures = [];

    public IReadOnlyCollection<Creature> Creatures =>
        _creatures.AsReadOnly();
    
    private Realm()
    {
        Id = RealmId.Empty();
        Name = string.Empty;
        Description = string.Empty;
        Attributes = RealmAttributes.Empty();
        CreatedAt = DateTime.UtcNow;
    }

    private Realm(
        RealmId id,
        string name,
        string description,
        RealmAttributes? attributes)
    {
        Id = id;
        Name = name;
        Description = description;
        Attributes = attributes ?? RealmAttributes.Empty();
        CreatedAt = DateTime.UtcNow;
    }

    public RealmId Id { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public RealmAttributes Attributes { get; private set; }

    public static Realm New(
        RealmId id,
        string name,
        string description,
        RealmAttributes? attributes = null)
    {
        return new Realm(id, name, description, attributes);
    }

    public void UpdateDetails(
        string name,
        string description,
        RealmAttributes? attributes)
    {
        Name = name;
        Description = description;
        Attributes = attributes ?? RealmAttributes.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}