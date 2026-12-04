using Domain.Realms;

namespace Application.Realms.Exceptions;

public abstract class RealmException : Exception
{
    protected RealmException(string message)
        : base(message)
    {
    }

    protected RealmException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public sealed class RealmAlreadyExistsException : RealmException
{
    public RealmAlreadyExistsException(string name)
        : base($"Realm with name '{name}' already exists.")
    {
        Name = name;
    }

    public string Name { get; }
}

public sealed class RealmNotFoundException : RealmException
{
    public RealmNotFoundException(RealmId realmId)
        : base($"Realm '{realmId}' was not found.")
    {
        RealmId = realmId;
    }

    public RealmId RealmId { get; }
}

public sealed class RealmHasCreaturesException : RealmException
{
    public RealmHasCreaturesException(RealmId realmId)
        : base($"Realm '{realmId}' has associated creatures.")
    {
        RealmId = realmId;
    }

    public RealmId RealmId { get; }
}

public sealed class RealmUnhandledException : RealmException
{
    public RealmUnhandledException(Exception innerException)
        : base(
            "An unexpected error occurred while processing the realm.",
            innerException)
    {
    }
}