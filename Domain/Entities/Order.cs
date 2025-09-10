using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

public class Order:BaseEntities
{
    public int UserId { get; set; }
    public decimal TotalAmount { get; set; }
    [Required]
    public required string Address { get; set; }
    public Status Status { get; set; }
    public List<OrderItem>? OrderItems { get; set; }
    public User? User { get; set; }
}