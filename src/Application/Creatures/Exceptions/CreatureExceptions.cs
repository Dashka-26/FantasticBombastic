using Domain.Categories;
using Domain.Creatures;
using Domain.Realms;

namespace Application.Creatures.Exceptions;

public abstract class CreatureException : Exception
{
    protected CreatureException(string message)
        : base(message)
    {
    }

    protected CreatureException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public sealed class CreatureAlreadyExistsException : CreatureException
{
    public CreatureAlreadyExistsException(string title)
        : base($"Creature with title '{title}' already exists.")
    {
        Title = title;
    }

    public string Title { get; }
}

public sealed class CreatureNotFoundException : CreatureException
{
    public CreatureNotFoundException(CreatureId creatureId)
        : base($"Creature '{creatureId}' was not found.")
    {
        CreatureId = creatureId;
    }

    public CreatureId CreatureId { get; }
}

public sealed class CreatureRealmNotFoundException : CreatureException
{
    public CreatureRealmNotFoundException(RealmId realmId)
        : base($"Realm '{realmId}' was not found.")
    {
        RealmId = realmId;
    }

    public RealmId RealmId { get; }
}

public sealed class CreatureCategoriesNotFoundException : CreatureException
{
    public CreatureCategoriesNotFoundException(IReadOnlyList<CategoryId> categoryIds)
        : base($"Categories not found: {string.Join(", ", categoryIds)}.")
    {
        CategoryIds = categoryIds;
    }

    public IReadOnlyList<CategoryId> CategoryIds { get; }
}

public sealed class CreatureUnhandledException : CreatureException
{
    public CreatureUnhandledException(Exception innerException)
        : base(
            "An unexpected error occurred while processing the creature.",
            innerException)
    {
    }
}