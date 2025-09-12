using System.Net;
using Domain.DTOs.OrderDto;
using Domain.Entities;
using Domain.Filter;
using Domain.Responces;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Infrastructure.Services;

public class OrderServices(DataContext context, ILogger<OrderServices>log):IOrderServices
{
    public async Task<Responce<string>> CreateOrder(CreateOrderDto create)
    {
        try
        {
            Log.Information("Creating order");
            var orderItem = context.OrderItems
                .Include(o => o.Pizza);
            if (orderItem == null) return new Responce<string>(HttpStatusCode.NotFound,"Order Item not found");
            var newOrder = new Order()
            {
                UserId = create.UserId,
                TotalAmount = orderItem.Sum(x => x.Pizza.Price * x.Quantity),
                Address = create.Address,
                Status = create.Status,
            };
            await context.Orders.AddAsync(newOrder);
            var res = await context.SaveChangesAsync();
            if (res > 0)
            {
                Log.Information("Order created");
            }
            else
            {
                Log.Fatal("Order creation failed");
            }
            return res > 0
                ? new Responce<string>(HttpStatusCode.OK,"Order Created")
                : new Responce<string>(HttpStatusCode.NotFound,"Order  not created");
        }
        catch (Exception e)
        {
            Log.Error("Error in creating order");
            return new Responce<string>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<Responce<string>> UpdateStatusOrder(UpdateOrderDto update)
    {
        try
        {
            Log.Information("Updating order");
            var order = await context.Orders.FirstOrDefaultAsync(x=>x.Id == update.Id);
            if(order == null) return new Responce<string>(HttpStatusCode.NotFound,"Order not found");
            order.Status = update.Status;
            var res = await context.SaveChangesAsync();
            if (res > 0)
            {
                Log.Information("Order updated");
            }
            else
            {
                Log.Fatal("Order updation failed");
            }
            return res > 0
                ? new Responce<string>(HttpStatusCode.OK,"Order Updated")
                : new Responce<string>(HttpStatusCode.NotFound,"Order  not updated");
        }
        catch (Exception e)
        {
            Log.Error("Error in updating order");
            return new Responce<string>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<Responce<string>> DeleteOrder(int id)
    {
        try
        {
            Log.Information("Deleting order");
            var delete =  await context.Orders.FirstOrDefaultAsync(x => x.Id == id);
            if (delete == null) return new Responce<string>(HttpStatusCode.NotFound,"Order not found");
            context.Orders.Remove(delete);
            var res = await context.SaveChangesAsync();
            if (res > 0)
            {
                Log.Information("Order deleted");
            }
            else
            {
                Log.Fatal("Order deletion failed");
            }
            return res > 0
                ? new Responce<string>(HttpStatusCode.OK,"Order Deleted")
                : new Responce<string>(HttpStatusCode.NotFound,"Order  not deleted");
        }
        catch (Exception e)
        {
            Log.Error("Error in deleting order");
            return new Responce<string>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<PaginationResponce<List<GetOrderDto>>> GetOrders(OrderFilter filter)
    {
        try
        {
            Log.Information("Getting orders");
            var query = context.Orders.AsQueryable();
            if (filter.Id.HasValue)
            {
                query = query.Where(x => x.Id == filter.Id);
            }

            if (filter.UserId.HasValue)
            {
                query = query.Where(x => x.UserId == filter.UserId);
                
            }

            if (filter.TotalAmount.HasValue)
            {
                query = query.Where(x => x.TotalAmount == filter.TotalAmount);
            }

            if (!string.IsNullOrWhiteSpace(filter.Address))
            {
                query = query.Where(x => x.Address.Contains(filter.Address));
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(x => x.Status == filter.Status);
            }
            var total = await query.CountAsync();
            var skip = (filter.PageNumber - 1) * filter.PageSize;
            var orders = await query.Skip(skip).Take(filter.PageSize).ToListAsync();
            if (orders.Count() == 0)
            {
                Log.Error("Orders not found");
            }
            if(orders.Count() == 0) return new PaginationResponce<List<GetOrderDto>>(HttpStatusCode.NotFound,"Orders not found");
            var dtos = orders.Select(x=>new GetOrderDto()
            {
                Id = x.Id,
                UserId = x.UserId,
                TotalAmount = x.TotalAmount,
                Address = x.Address,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdateAt
            }).ToList();
            return new PaginationResponce<List<GetOrderDto>>(dtos,total,filter.PageNumber,filter.PageSize);
        }
        catch (Exception e)
        {
            Log.Error("Error in getting orders");
            return new PaginationResponce<List<GetOrderDto>>(HttpStatusCode.InternalServerError, e.Message);
        }
    }

    public async Task<Responce<GetOrderDto>> GetOrderById(int id)
    {
        try
        {
            Log.Information("Getting order By Id");
            var  order = await context.Orders.FirstOrDefaultAsync(x => x.Id == id);
            if (order == null) return new Responce<GetOrderDto>(HttpStatusCode.NotFound,"Order not found");
            var res = new GetOrderDto()
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalAmount = order.TotalAmount,
                Address = order.Address,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdateAt
            };
            return new Responce<GetOrderDto>(res);
        }
        catch (Exception e)
        {
            Log.Error("Error in getting order");
            return new Responce<GetOrderDto>(HttpStatusCode.InternalServerError, e.Message);
        }
    }
}