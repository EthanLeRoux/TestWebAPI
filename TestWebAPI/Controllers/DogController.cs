using Microsoft.AspNetCore.Mvc;
using TestWebAPI.Models;
using TestWebAPI.Services;

namespace TestWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DogsController : ControllerBase
{
    private readonly DogService _dogService;

    public DogsController(DogService dogService)
    {
        _dogService = dogService;
    }

    // GET /api/dogs
    [HttpGet]
    public ActionResult<List<Dog>> Get()
    {
        return _dogService.Get();
    }

    // GET /api/dogs/{id}
    [HttpGet("{id}")]
    public ActionResult<Dog> Get(string id)
    {
        var dog = _dogService.Get(id);
        if (dog == null) return NotFound();
        return Ok(dog);
    }

    // POST /api/dogs
    [HttpPost]
    public ActionResult<Dog> Create(Dog dog)
    {
        _dogService.Create(dog);
        return CreatedAtAction(nameof(Get), new { id = dog.Id }, dog);
    }

    // DELETE /api/dogs/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        _dogService.Remove(id);
        return NoContent();
    }
}
