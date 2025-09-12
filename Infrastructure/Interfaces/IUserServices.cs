using Domain.DTOs.UserDto;
using Domain.Filter;
using Domain.Responces;

namespace Infrastructure.Interfaces;

public interface IUserServices
{
    Task<Responce<string>> CreateUser(CreateUserDto dto);
    Task<PaginationResponce<List<GetUserDto>>> GetAllUsers(UserFilter filter);
}