using System.Net;
using Domain.DTOs.UserDto;
using Domain.Entities;
using Domain.Filter;
using Domain.Responces;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class UserServices(DataContext context):IUserServices
{
    public async Task<Responce<string>> CreateUser(CreateUserDto dto)
    {
        try
        { 
            var newUser = new User()
            {
                UserName = dto.UserName,
                FullName = dto.FullName,
                Gender = dto.Gender,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                CreatedAt = DateTime.UtcNow,
                UpdateAt = DateTime.UtcNow
            };
            await context.Users.AddAsync(newUser);
            var res = await context.SaveChangesAsync();
            return res > 0
                ? new Responce<string>(HttpStatusCode.Created,"User created")
                : new Responce<string>(HttpStatusCode.BadRequest,"Error");
        }
        catch (Exception e)
        {
            return new Responce<string>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<PaginationResponce<List<GetUserDto>>> GetAllUsers(UserFilter filter)
    {
        try
        {
            var query = context.Users.AsQueryable();
            if (filter.Id.HasValue)
            {
                query = query.Where(x => x.Id == filter.Id);
            }

            if (!string.IsNullOrEmpty(filter.UserName))
            {
                query = query.Where(x => x.UserName.Contains(filter.UserName));
            }

            if (!string.IsNullOrEmpty(filter.FullName))
            {
                query = query.Where(x => x.FullName.Contains(filter.FullName));
            }

            if (!string.IsNullOrEmpty(filter.Email))
            {
                query = query.Where(x => x.Email.Contains(filter.Email));
            }

            if (!string.IsNullOrEmpty(filter.Phone))
            {
                query = query.Where(x => x.Phone.Contains(filter.Phone));
            }

            if (!string.IsNullOrEmpty(filter.Address))
            {
                query = query.Where(x => x.Address.Contains(filter.Address));
            }

            if (filter.Gender.HasValue)
            {
                query = query.Where(x => x.Gender == filter.Gender);
            }
            var total = await query.CountAsync();
            var skip = (filter.PageNumber - 1) * filter.PageSize;
            var users = await query.Skip(skip).Take(filter.PageSize).ToListAsync();
            if(users.Count == 0) return new PaginationResponce<List<GetUserDto>>(HttpStatusCode.NotFound,"User not found");
            var dtos = users.Select(x=> new GetUserDto()
            {
                Id = x.Id,
                UserName = x.UserName,
                FullName = x.FullName,
                Gender = x.Gender,
                Email = x.Email,
                Phone = x.Phone,
                Address = x.Address,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdateAt
            }).ToList();
            return new PaginationResponce<List<GetUserDto>>(dtos, total, filter.PageNumber, filter.PageSize);
        }
        catch (Exception e)
        {
            return new PaginationResponce<List<GetUserDto>>(HttpStatusCode.InternalServerError, e.Message);
        }
    }
}