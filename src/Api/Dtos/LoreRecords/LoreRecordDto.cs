using Domain.LoreRecords;

namespace Api.Dtos.LoreRecords;

public sealed record LoreRecordDto(
    Guid Id,
    Guid CreatureId,
    string AuthorName,
    string Content,
    DateTime RecordedAt)
{
    public static LoreRecordDto FromDomainModel(LoreRecord record)
    {
        return new LoreRecordDto(
            record.Id.Value,
            record.CreatureId.Value,
            record.AuthorName,
            record.Content,
            record.RecordedAt);
    }
}