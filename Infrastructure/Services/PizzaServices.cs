using System.Net;
using Domain.DTOs.PizzaDto;
using Domain.Filter;
using Domain.Responces;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;
using Pizza = Domain.Entities.Pizza;

namespace Infrastructure.Services;

public class PizzaServices(DataContext context, ILogger<PizzaServices> log):IPizzaServices
{
    public async Task<Responce<string>> CreatePizza(CreatePizzaDto pizza)
    {
        try
        {
            Log.Information("Creating a new Pizza");
            var newPizza = new Pizza()
            {
                Name = pizza.Name,
                Price = pizza.Price,
                Description = pizza.Description,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdateAt = DateTime.UtcNow,
            };
            await context.Pizzas.AddAsync(newPizza);
            var res = await context.SaveChangesAsync();
            if (res > 0)
            {
                Log.Information("Successfully created a new Pizza");
            }
            else
            {
                Log.Fatal("Failed to create a new Pizza");
            }
            return res > 0
                ? new Responce<string>($"Pizza Created Successfully!")
                : new Responce<string>($"Pizza Creation Failed");
        }
        catch (Exception e)
        {
            Log.Error("Error in adding pizza.");
            return new Responce<string>(e.Message);
        }
    }

    public async Task<Responce<string>> UpdatePizza(UpdatePizzaDto pizza)
    {
        try
        {
            Log.Information("Updating pizza.");
            var updatedPizza = await context.Pizzas.FirstOrDefaultAsync(x=>x.Id == pizza.Id);
            if (updatedPizza == null) return new Responce<string>($"Pizza Not Found");
            updatedPizza.Name = pizza.Name;
            updatedPizza.Price = pizza.Price;
            updatedPizza.Description = pizza.Description;
            updatedPizza.UpdateAt = DateTime.UtcNow;
            var res =  await context.SaveChangesAsync();
            if (res > 0)
            {
                Log.Information("Updated pizza.");
            }
            else
            {
                Log.Fatal("Pizza could not be updated");
            }
            return res > 0
                ? new Responce<string>($"Pizza Updated Successfully!")
                : new Responce<string>($"Pizza Update Failed");
        }
        catch (Exception e)
        {
            Log.Error("Error in updating pizza.");
            return new Responce<string>(e.Message);
        }
    }

    public async Task<Responce<string>> DeletePizza(int id)
    {
        try
        {
            Log.Information("Deleting pizza.");
            var deletedPizza = await context.Pizzas.FirstOrDefaultAsync(x => x.Id == id);
            if (deletedPizza == null) return new Responce<string>($"Pizza Not Found");
            deletedPizza.IsDeleted = true;
            var res = await context.SaveChangesAsync();
            if (res > 0)
            {
                Log.Information("Deleted pizza.");
            }
            else
            {
                Log.Fatal("Pizza could not be deleted");
            }
            return res > 0
                ? new Responce<string>($"Pizza Deleted Successfully!")
                : new Responce<string>($"Pizza Delete Failed");
        }
        catch (Exception e)
        {
            Log.Error("Error in delete pizza.");
            return new Responce<string>(e.Message);
        }
    }

    public async Task<Responce<GetPizzaDto>> GetPizzaById(int id)
    {
        try
        {
            Log.Information("Getting pizza by Id.");
            var pizza = await context.Pizzas.FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == false);
            if(pizza == null) return new Responce<GetPizzaDto>(HttpStatusCode.NotFound,"Pizza Not Found");
            var dto = new GetPizzaDto()
            {
                Id = pizza.Id,
                Name = pizza.Name,
                Price = pizza.Price,
                Description = pizza.Description,
                CreatedAt = pizza.CreatedAt,
                UpdatedAt = pizza.UpdateAt,
            };
            return new Responce<GetPizzaDto>(dto);
        }
        catch (Exception e)
        {
            Log.Error("Error in getting pizza.");
           return new Responce<GetPizzaDto>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<PaginationResponce<List<GetPizzaDto>>> GetAllPizzas(PizzaFilter filter)
    {
        try
        {
            Log.Information("Getting all pizzas.");
            var query = context.Pizzas.AsQueryable();
            if (filter.Id.HasValue)
            {
                query = query.Where(x => x.Id == filter.Id);
            }

            if (!string.IsNullOrEmpty(filter.Name))
            {
                query = query.Where(x => x.Name.Contains(filter.Name));
            }

            if (filter.Price.HasValue)
            {
                query = query.Where(x => x.Price >= filter.Price);
            }

            if (!string.IsNullOrEmpty(filter.Description))
            {
                query = query.Where(x => x.Description.Contains(filter.Description));
            }
            query = query.Where(x => x.IsDeleted == false);
            var total = await query.CountAsync();
            var skip = (filter.PageNumber - 1) * filter.PageSize;
            var pizzas = await query.Skip(skip).Take(filter.PageSize).ToListAsync();
            if(pizzas.Count == 0) return new PaginationResponce<List<GetPizzaDto>>(HttpStatusCode.NotFound,"Pizza Not Found");
            var dtos = pizzas.Select(x=>new GetPizzaDto()
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                Description = x.Description,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdateAt,
            }).ToList();
            return new PaginationResponce<List<GetPizzaDto>>(dtos, total,filter.PageNumber,filter.PageSize);
        }
        catch (Exception e)
        {
            Log.Error("Error in getting all pizzas.");
            return new PaginationResponce<List<GetPizzaDto>>(HttpStatusCode.InternalServerError, e.Message);
        }
    }
}