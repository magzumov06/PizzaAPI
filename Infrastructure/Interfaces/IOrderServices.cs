using Domain.DTOs.OrderDto;
using Domain.Filter;
using Domain.Responces;

namespace Infrastructure.Interfaces;

public interface IOrderServices
{
    Task<Responce<string>> CreateOrder(CreateOrderDto create);
    Task<Responce<string>> UpdateStatusOrder(UpdateOrderDto update);
    Task<Responce<string>> DeleteOrder(int id);
    Task<PaginationResponce<List<GetOrderDto>>> GetOrders(OrderFilter filter);
    Task<Responce<GetOrderDto>> GetOrderById(int id);
}