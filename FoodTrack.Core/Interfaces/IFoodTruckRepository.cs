using FoodTrack.Core.Entities;
namespace FoodTrack.Core.Interfaces;
public interface IFoodTruckRepository
{
    Task<FoodTruck?> GetByIdAsync(int id);
    Task<IEnumerable<FoodTruck>> GetAllAsync();
    Task AddAsync(FoodTruck foodTruck);
}