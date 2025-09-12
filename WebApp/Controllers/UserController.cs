using Domain.DTOs.UserDto;
using Domain.Filter;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserServices services):ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserDto dto)
    {
        var res = await services.CreateUser(dto);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetUser([FromQuery] UserFilter filter)
    {
        var res = await services.GetAllUsers(filter);
        return Ok(res);
    }
}