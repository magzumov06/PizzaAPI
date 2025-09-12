using Domain.DTOs.OrderDto;
using Domain.Filter;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;


[ApiController]
[Route("api/[controller]")]
public class OrderController(IOrderServices service):Controller
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        var res = await service.CreateOrder(dto);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateOrderDto dto)
    {
        var res = await service.UpdateStatusOrder(dto);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> Get(OrderFilter filter)
    {
        var res = await service.GetOrders(filter);
        return Ok(res);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var res = await service.GetOrderById(id);
        return Ok(res);
    }
}