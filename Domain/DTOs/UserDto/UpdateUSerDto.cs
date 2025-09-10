using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.DTOs.UserDto;

public class UpdateUSerDto
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string FullName { get; set; }
    [Phone]
    [StringLength(12,  MinimumLength = 9)]
    public string Phone {get; set;}
    [EmailAddress]
    public string Email { get; set; }
    public Gender Gender { get; set; }
    public string Address { get; set; }
}