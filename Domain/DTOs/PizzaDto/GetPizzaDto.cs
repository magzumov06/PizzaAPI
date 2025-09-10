namespace Domain.DTOs.PizzaDto;

public class GetPizzaDto:UpdatePizzaDto
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}