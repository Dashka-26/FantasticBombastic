namespace Infrastructure.Settings;

public class StorageSettings
{
    public const string SectionName = "Storage";

    public string BasePath { get; init; } = "Storage";
}