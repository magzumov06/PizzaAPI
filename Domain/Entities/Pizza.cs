using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Pizza:BaseEntities
{
    [Required]
    public required string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public List<OrderItem>? OrderItems { get; set; }
}