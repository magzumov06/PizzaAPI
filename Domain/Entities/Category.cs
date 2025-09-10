using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Category:BaseEntities
{
    [Required]
    public required string Name { get; set; }
    public string? Description { get; set; }
    public List<Pizza>? Pizzas { get; set; }
}