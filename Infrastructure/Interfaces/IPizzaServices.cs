using Domain.DTOs.PizzaDto;
using Domain.Filter;
using Domain.Responces;

namespace Infrastructure.Interfaces;

public interface IPizzaServices
{
    Task<Responce<string>> CreatePizza(CreatePizzaDto pizza);
    Task<Responce<string>> UpdatePizza(UpdatePizzaDto pizza);
    Task<Responce<string>> DeletePizza(int id);
    Task<Responce<GetPizzaDto>> GetPizzaById(int id);
    Task<PaginationResponce<List<GetPizzaDto>>> GetAllPizzas(PizzaFilter filter);
}