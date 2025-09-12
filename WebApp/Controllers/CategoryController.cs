using Domain.DTOs.CategoryDto;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CategoryController(ICategoryServices service) : Controller
{
    [HttpPost]
    public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
    {
        var res =  await service.CreateCategory(dto);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCategory(UpdateCategoryDto dto)
    {
        var res = await service.UpdateCategory(dto);
        return Ok(res);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var res = await service.DeleteCategory(id);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var res = await service.GetAllCategories();
        return Ok(res);
    }
}