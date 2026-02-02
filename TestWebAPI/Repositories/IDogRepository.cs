using TestWebAPI.Models;
using System.Collections.Generic;

namespace TestWebAPI.Repositories;

public interface IDogRepository
{
    List<Dog> GetAll();
    Dog GetById(string id);
    Dog Create(Dog newDog);
    void Delete(string id);
}