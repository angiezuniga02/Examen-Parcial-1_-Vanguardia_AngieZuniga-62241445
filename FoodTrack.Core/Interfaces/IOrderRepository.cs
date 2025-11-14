using FoodTrack.Core.Entities;
namespace FoodTrack.Core.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task<IEnumerable<Order>> GetByFoodTruckIdAsync(int foodTruckId);
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
}