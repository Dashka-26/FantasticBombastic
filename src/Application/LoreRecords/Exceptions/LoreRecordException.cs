using Domain.Creatures;
using Domain.LoreRecords;

namespace Application.LoreRecords.Exceptions;

public abstract class LoreRecordException : Exception
{
    protected LoreRecordException(string message)
        : base(message)
    {
    }

    protected LoreRecordException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}

public sealed class LoreRecordNotFoundException : LoreRecordException
{
    public LoreRecordNotFoundException(
        CreatureId creatureId,
        LoreRecordId recordId)
        : base(
            $"Lore record '{recordId}' was not found " +
            $"for creature '{creatureId}'.")
    {
        CreatureId = creatureId;
        RecordId = recordId;
    }

    public CreatureId CreatureId { get; }

    public LoreRecordId RecordId { get; }
}

public sealed class LoreRecordCreatureNotFoundException
    : LoreRecordException
{
    public LoreRecordCreatureNotFoundException(CreatureId creatureId)
        : base($"Creature '{creatureId}' was not found.")
    {
        CreatureId = creatureId;
    }

    public CreatureId CreatureId { get; }
}

public sealed class LoreRecordUnhandledException : LoreRecordException
{
    public LoreRecordUnhandledException(Exception innerException)
        : base(
            "An unexpected error occurred while processing the lore record.",
            innerException)
    {
    }
}