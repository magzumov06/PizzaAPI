using Domain.Enums;

namespace Domain.DTOs.OrderDto;

public class UpdateOrderDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Address { get; set; }
    public Status Status { get; set; }
}