using FoodTrack.Core.Entities;
using FoodTrack.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace FoodTrack.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    public OrdersController(IOrderService orderService) => _orderService = orderService;

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(int foodTruckId, List<OrderItem> items)
    {
        try
        {
            var order = await _orderService.CreateOrderAsync(foodTruckId, items);
            return CreatedAtAction(
                nameof(GetByFoodTruck),
                new { foodTruckId = foodTruckId },
                order);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, OrderStatus newStatus)
    {
        try
        {
            await _orderService.ChangeOrderStatusAsync(id, newStatus);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpGet("by-foodtruck/{foodTruckId}")]
    public async Task<ActionResult<IEnumerable<Order>>> GetByFoodTruck(int foodTruckId) =>
        Ok(await _orderService.GetOrdersByFoodTruckAsync(foodTruckId));
}