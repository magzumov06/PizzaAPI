namespace Domain.DTOs.CategoryDto;

public class UpdateCategoryDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
}