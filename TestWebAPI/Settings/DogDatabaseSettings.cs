namespace TestWebAPI.Settings;

public class DogDatabaseSettings
{
    public required string ConnectionString { get; set; }
    public required string DatabaseName { get; set; }
    public required string DogsCollectionName { get; set; }
}