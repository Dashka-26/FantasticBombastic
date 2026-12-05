using Domain.Creatures;
using Domain.LoreRecords;

namespace Tests.Data;

public static class LoreRecordsTestData
{
    public static LoreRecord FirstTestRecord(CreatureId creatureId)
        => LoreRecord.New(
            LoreRecordId.New(),
            creatureId,
            "First Researcher",
            "The creature was observed near a mountain lake.");

    public static LoreRecord SecondTestRecord(CreatureId creatureId)
        => LoreRecord.New(
            LoreRecordId.New(),
            creatureId,
            "Second Researcher",
            "The creature becomes active shortly after sunset.");
}