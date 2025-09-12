using Domain.DTOs.CategoryDto;
using Domain.Responces;

namespace Infrastructure.Interfaces;

public interface ICategoryServices
{
    Task<Responce<string>> CreateCategory(CreateCategoryDto dto);
    Task<Responce<string>> UpdateCategory(UpdateCategoryDto dto);
    Task<Responce<string>> DeleteCategory(int id);
    Task<Responce<GetCategoryDto>> GetCategory(int id);
    Task<Responce<List<GetCategoryDto>>> GetAllCategories();
}