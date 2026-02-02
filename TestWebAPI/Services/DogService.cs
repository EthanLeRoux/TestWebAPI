using TestWebAPI.Models;
using TestWebAPI.Repositories;
using System.Collections.Generic;

namespace TestWebAPI.Services;

public class DogService
{
    private readonly IDogRepository _repo;

    public DogService(IDogRepository repo)
    {
        _repo = repo;
    }

    public List<Dog> Get() => _repo.GetAll();

    public Dog Get(string id) => _repo.GetById(id);

    public Dog Create(Dog dog) => _repo.Create(dog);

    public void Remove(string id) => _repo.Delete(id);
}
