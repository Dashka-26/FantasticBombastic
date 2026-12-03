using Domain.Creatures;

namespace Domain.LoreRecords;

public class LoreRecord
{
    private LoreRecord(
        LoreRecordId id,
        CreatureId creatureId,
        string authorName,
        string content,
        DateTime recordedAt)
    {
        Id = id;
        CreatureId = creatureId;
        AuthorName = authorName;
        Content = content;
        RecordedAt = recordedAt;
    }

    public LoreRecordId Id { get; private set; }

    public CreatureId CreatureId { get; private set; }

    public string AuthorName { get; private set; }

    public string Content { get; private set; }

    public DateTime RecordedAt { get; private set; }

    public static LoreRecord New(
        LoreRecordId id,
        CreatureId creatureId,
        string authorName,
        string content)
    {
        return new LoreRecord(
            id,
            creatureId,
            authorName,
            content,
            DateTime.UtcNow);
    }
}