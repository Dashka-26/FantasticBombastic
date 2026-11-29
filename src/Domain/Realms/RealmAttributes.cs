namespace Domain.Realms;

public class RealmAttributes
{
    private RealmAttributes()
    {
    }

    private RealmAttributes(
        string? climate,
        int? magicDensity,
        bool? isAccessibleToHumans)
    {
        Climate = climate;
        MagicDensity = magicDensity;
        IsAccessibleToHumans = isAccessibleToHumans;
    }

    public string? Climate { get; private set; }

    public int? MagicDensity { get; private set; }

    public bool? IsAccessibleToHumans { get; private set; }

    public static RealmAttributes Empty() =>
        new(null, null, null);

    public static RealmAttributes New(
        string? climate,
        int? magicDensity,
        bool? isAccessibleToHumans) =>
        new(climate, magicDensity, isAccessibleToHumans);
}