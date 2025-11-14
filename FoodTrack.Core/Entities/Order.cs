namespace FoodTrack.Core.Entities;

public class Order
{
    public int Id { get; set; }
    public int FoodTruckId { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public OrderStatus Estado { get; set; } = OrderStatus.Creada;
    public decimal Total { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public void CalcularTotal() => Total = Items.Sum(item => item.Precio * item.Cantidad);
}
