namespace FoodTrack.Core.Entities;

public class EventLog
{
    public int OrderId { get; set; }
    public OrderStatus EstadoAnterior { get; set; }
    public OrderStatus EstadoNuevo { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}
