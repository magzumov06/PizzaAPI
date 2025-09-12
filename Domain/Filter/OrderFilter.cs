using Domain.Enums;

namespace Domain.Filter;

public class OrderFilter:BaseFilter
{
    public int? Id { get; set; }
    public int? UserId { get; set; }
    public decimal? TotalAmount { get; set; }
    public string? Address { get; set; }
    public Status? Status { get; set; }
}