using FoodTrack.Core.Entities;
using FoodTrack.Core.Interfaces;
namespace FoodTrack.Infrastructure.Repositories;

public class EventLogRepository : IEventLogRepository
{
    private readonly List<EventLog> _eventLogs = new();

    public Task AddAsync(EventLog eventLog)
    {
        _eventLogs.Add(eventLog);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<EventLog>> GetByOrderIdAsync(int orderId) =>
        Task.FromResult(_eventLogs.Where(e => e.OrderId == orderId));
}