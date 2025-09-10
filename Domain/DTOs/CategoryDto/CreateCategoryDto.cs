using System.ComponentModel.DataAnnotations;
using Domain.Entities;

namespace Domain.DTOs.CategoryDto;

public class CreateCategoryDto
{
    [Required]
    public required string Name { get; set; }
    public string? Description { get; set; }
}