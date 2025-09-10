using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

public class User:BaseEntities
{
    [Required]
    public string UserName { get; set; }
    public required string FullName { get; set; }
    [Phone]
    [StringLength(12,  MinimumLength = 9)]
    public required string Phone {get; set;}
    [EmailAddress]
    public required string Email { get; set; }
    public Gender Gender { get; set; }
    public string Address { get; set; }
    public List<Order>? Orders { get; set; }
}