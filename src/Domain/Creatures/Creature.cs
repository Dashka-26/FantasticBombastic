using Domain.CreatureImages;
using Domain.Realms;
using Domain.LoreRecords;

namespace Domain.Creatures;

public class Creature
{
    public CreatureId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public RealmId RealmId { get; private set; }
    public Realm? Realm { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    public CreatureAttributes Attributes { get; private set; } = CreatureAttributes.Empty();

    public ICollection<CreatureCategory> Categories { get; private set; } = [];
    public ICollection<CreatureImage> Images { get; private set; } = [];
    
    private readonly List<LoreRecord> _loreRecords = [];

    public IReadOnlyCollection<LoreRecord> LoreRecords =>
        _loreRecords.AsReadOnly();

    private Creature(
        CreatureId id,
        string title,
        string description,
        RealmId realmId,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        Id = id;
        Title = title;
        Description = description;
        RealmId = realmId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Creature New(
        CreatureId id,
        string title,
        string description,
        RealmId realmId,
        CreatureAttributes? attributes = null)
    {
        return new Creature(id, title, description, realmId, DateTime.UtcNow, null)
        {
            Attributes = attributes ?? CreatureAttributes.Empty()
        };
    }

    public void UpdateDetails(
        string title,
        string description,
        RealmId realmId,
        CreatureAttributes? attributes = null)
    {
        Title = title;
        Description = description;
        RealmId = realmId;
        Attributes = attributes ?? CreatureAttributes.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}