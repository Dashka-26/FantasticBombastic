namespace Api.Dtos.LoreRecords;

public sealed record CreateLoreRecordDto(
    string AuthorName,
    string Content);