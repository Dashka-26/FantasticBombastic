using Domain.Creatures;

namespace Domain.CreatureImages;

public class CreatureImage
{
    public CreatureImageId Id { get; }
    public string OriginalName { get; private set; }
    public CreatureId CreatureId { get; private set; }
    public Creature? Creature { get; private set; }

    private CreatureImage(CreatureImageId id, string originalName, CreatureId creatureId)
    {
        Id = id;
        OriginalName = originalName;
        CreatureId = creatureId;
    }

    public static CreatureImage New(CreatureImageId id, string originalName, CreatureId creatureId)
        => new(id, originalName, creatureId);

    public string GetStoragePath()
        => $"{CreatureId}/{Id}{Path.GetExtension(OriginalName)}";
}