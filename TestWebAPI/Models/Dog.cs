using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TestWebAPI.Models;

public class Dog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } = null!;

    [BsonElement("name")]
    public required string Name { get; set; }
    [BsonElement("breed")]
    public required string Breed { get; set; }
}