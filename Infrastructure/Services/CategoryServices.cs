using System.Net;
using Domain.DTOs.CategoryDto;
using Domain.Entities;
using Domain.Responces;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Infrastructure.Services;

public class CategoryServices(DataContext context): ICategoryServices
{
    public async Task<Responce<string>> CreateCategory(CreateCategoryDto dto)
    {
        try
        {
            Log.Information("Creating new category");
            var newCategory = new Category()
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                UpdateAt = DateTime.UtcNow,
            };
            context.Categories.Add(newCategory);
            var res = await context.SaveChangesAsync();
            if (res > 0)
            {
                Log.Information("Category created");
            }
            else
            {
                Log.Fatal("Category creation failed");
            }
            return res > 0
                ? new Responce<string>(HttpStatusCode.Created,"Category Created")
                : new Responce<string>(HttpStatusCode.BadRequest,"Category Not Created");
        }
        catch (Exception e)
        {
            Log.Fatal("Category creation failed");
            return new Responce<string>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<Responce<string>> UpdateCategory(UpdateCategoryDto dto)
    {
        try
        {
            Log.Information("Updating category");
            var category = await context.Categories.FirstOrDefaultAsync(x=>x.Id == dto.Id);
            if(category == null) return new Responce<string>(HttpStatusCode.NotFound,"Category not found");
            category.Name = dto.Name;
            category.Description = dto.Description;
            category.UpdateAt = DateTime.UtcNow;
            var res = await context.SaveChangesAsync();
            if (res > 0)
            {
                Log.Information("Category updated");
            }
            else
            {
                Log.Fatal("Category updation failed");
            }
            return res > 0
                ? new Responce<string>(HttpStatusCode.OK,"Category Updated")
                : new Responce<string>(HttpStatusCode.BadRequest,"Category Not Updated");
        }
        catch (Exception e)
        {
            Log.Error("Category updation failed");
            return new Responce<string>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<Responce<string>> DeleteCategory(int id)
    {
        try
        {
            Log.Information("Deleting category");
            var category = await context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if(category == null) return new Responce<string>(HttpStatusCode.NotFound,"Category not found");
            context.Categories.Remove(category);
            var res = await context.SaveChangesAsync();
            if (res > 0)
            {
                Log.Information("Category deleted");
            }
            else
            {
                Log.Fatal("Category deletion failed");
            }
            return res > 0
                ? new Responce<string>(HttpStatusCode.OK,"Category Deleted")
                : new Responce<string>(HttpStatusCode.BadRequest,"Category Not Deleted");
        }
        catch (Exception e)
        {
            Log.Error("Category deletion failed");
            return new Responce<string>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<Responce<GetCategoryDto>> GetCategory(int id)
    {
        try
        {
            Log.Information("Getting category");
            var category = await context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if(category == null) return new Responce<GetCategoryDto>(HttpStatusCode.NotFound,"Category not found");
            var dto = new GetCategoryDto()
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdateAt,
            };
            return new Responce<GetCategoryDto>(dto);
        }
        catch (Exception e)
        {
            Log.Error("Getting category failed");
            return new Responce<GetCategoryDto>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<Responce<List<GetCategoryDto>>> GetAllCategories()
    {
        try
        {
            Log.Information("Getting all categories");
            var category = await context.Categories.ToListAsync();
            if (category.Count == 0) return new Responce<List<GetCategoryDto>>(HttpStatusCode.NotFound,"Category not found");
            var dtos = category.Select(x=>new GetCategoryDto()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdateAt
            }).ToList();
            return new Responce<List<GetCategoryDto>>(dtos);
        }
        catch (Exception e)
        {
            Log.Error("Getting all categories failed");
            return new Responce<List<GetCategoryDto>>(HttpStatusCode.InternalServerError, e.Message);
        }
    }
}