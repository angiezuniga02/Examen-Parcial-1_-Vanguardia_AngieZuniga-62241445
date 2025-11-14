using FoodTrack.Core.Entities;
namespace FoodTrack.Core.Interfaces;

public interface IEventLogRepository
{
    Task AddAsync(EventLog eventLog);
    Task<IEnumerable<EventLog>> GetByOrderIdAsync(int orderId);
}