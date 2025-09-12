using Domain.DTOs.PizzaDto;
using Domain.Filter;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PizzaController(IPizzaServices services):Controller
{
    [HttpPost]
    public async Task<IActionResult> Create(CreatePizzaDto dto)
    {
        var res = await services.CreatePizza(dto);
        
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdatePizzaDto dto)
    {
        var res = await services.UpdatePizza(dto);
        return Ok(res);
    }
    
    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await services.DeletePizza(id);
        return Ok(res);
    }

    [HttpGet("{ById}")]
    public async Task<IActionResult> Get(int id)
    {
        var res = await services.GetPizzaById(id);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PizzaFilter filter)
    {
        var res = await services.GetAllPizzas(filter);
        return Ok(res);
    }
    
}