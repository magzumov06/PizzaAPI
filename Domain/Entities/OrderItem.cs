namespace Domain.Entities;

public class OrderItem:BaseEntities
{
    public int OrderId { get; set; }
    public int PizzaId { get; set; }
    public int Quantity { get; set; }
    public Pizza? Pizza { get; set; }
    public Order? Order { get; set; }
}