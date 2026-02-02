using TestWebAPI.Models;
using TestWebAPI.Settings;
using MongoDB.Driver;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using Microsoft.Extensions.Options;

namespace TestWebAPI.Repositories;

public class DogRepository : IDogRepository
{
    private readonly IMongoCollection<Dog> _dogs;

    public DogRepository(IOptions<DogDatabaseSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _dogs = database.GetCollection<Dog>(settings.Value.DogsCollectionName);
    }

    public List<Dog> GetAll()
    {
        return _dogs.Find(dog => true).ToList();
    }
    public Dog GetById(string id)
    {
        return _dogs.Find<Dog>(dog => dog.Id == id).FirstOrDefault();
    }
    public Dog Create(Dog newDog)
    {
        _dogs.InsertOne(newDog);
        return newDog;
    }
    public void Delete(string id)
    {
        _dogs.DeleteOne(dog => dog.Id == id);
    }
}