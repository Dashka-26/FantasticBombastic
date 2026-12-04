using Domain.CreatureImages;
using Domain.Creatures;

namespace Application.CreatureImages.Exceptions;

public abstract class CreatureImageException : Exception
{
    protected CreatureImageException(string message)
        : base(message)
    {
    }

    protected CreatureImageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public sealed class CreatureImageNotFoundException : CreatureImageException
{
    public CreatureImageNotFoundException(CreatureId creatureId, CreatureImageId imageId)
        : base($"Image '{imageId}' for creature '{creatureId}' was not found.")
    {
        CreatureId = creatureId;
        ImageId = imageId;
    }

    public CreatureId CreatureId { get; }
    public CreatureImageId ImageId { get; }
}

public sealed class CreatureImageCreatureNotFoundException : CreatureImageException
{
    public CreatureImageCreatureNotFoundException(CreatureId creatureId)
        : base($"Creature '{creatureId}' was not found.")
    {
        CreatureId = creatureId;
    }

    public CreatureId CreatureId { get; }
}

public sealed class CreatureImageUnhandledException : CreatureImageException
{
    public CreatureImageUnhandledException(Exception innerException)
        : base(
            "An unexpected error occurred while processing the creature image.",
            innerException)
    {
    }
}