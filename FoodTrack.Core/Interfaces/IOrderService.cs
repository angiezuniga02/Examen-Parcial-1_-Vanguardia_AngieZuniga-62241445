using FoodTrack.Core.Entities;
namespace FoodTrack.Core.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(int foodTruckId, List<OrderItem> items);
    Task ChangeOrderStatusAsync(int orderId, OrderStatus newStatus);
    Task<IEnumerable<Order>> GetOrdersByFoodTruckAsync(int foodTruckId);
}