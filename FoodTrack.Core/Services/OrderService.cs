// FoodTrack.Core/Services/OrderService.cs
using FoodTrack.Core.Entities;
using FoodTrack.Core.Interfaces;
namespace FoodTrack.Core.Services;
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IEventLogRepository _eventLogRepository;
    private readonly IFoodTruckRepository _foodTruckRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IEventLogRepository eventLogRepository,
        IFoodTruckRepository foodTruckRepository)
    {
        _orderRepository = orderRepository;
        _eventLogRepository = eventLogRepository;
        _foodTruckRepository = foodTruckRepository;
    }

    public async Task<Order> CreateOrderAsync(int foodTruckId, List<OrderItem> items)
    {
        var foodTruck = await _foodTruckRepository.GetByIdAsync(foodTruckId);
        if (foodTruck == null) throw new ArgumentException("FoodTruck no encontrado");

        var order = new Order { FoodTruckId = foodTruckId, Items = items };
        order.CalcularTotal();

        await _orderRepository.AddAsync(order);

        // Registrar evento
        await _eventLogRepository.AddAsync(new EventLog
        {
            OrderId = order.Id,
            EstadoAnterior = OrderStatus.Creada,
            EstadoNuevo = OrderStatus.Creada
        });

        return order;
    }

    public async Task ChangeOrderStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null) throw new ArgumentException("Orden no encontrada");

        var oldStatus = order.Estado;
        order.Estado = newStatus;

        await _orderRepository.UpdateAsync(order);

        // Registrar evento
        await _eventLogRepository.AddAsync(new EventLog
        {
            OrderId = orderId,
            EstadoAnterior = oldStatus,
            EstadoNuevo = newStatus
        });
    }

    public async Task<IEnumerable<Order>> GetOrdersByFoodTruckAsync(int foodTruckId) =>
        await _orderRepository.GetByFoodTruckIdAsync(foodTruckId);
}