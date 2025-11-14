using FoodTrack.Core.Entities;
using FoodTrack.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace FoodTrack.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class FoodTrucksController : ControllerBase
{
    private readonly IFoodTruckRepository _repository;
    public FoodTrucksController(IFoodTruckRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FoodTruck>>> GetAll() =>
        Ok(await _repository.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<FoodTruck>> GetById(int id)
    {
        var foodTruck = await _repository.GetByIdAsync(id);
        return foodTruck == null ? NotFound() : Ok(foodTruck);
    }

    [HttpPost]
    public async Task<ActionResult<FoodTruck>> Create(FoodTruck foodTruck)
    {
        await _repository.AddAsync(foodTruck);
        return CreatedAtAction(nameof(GetById), new { id = foodTruck.Id }, foodTruck);
    }
}