
using MiniShop.Models.DTOs;

namespace MiniShop.Service.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();

    Task<CategoryDto> GetByIdAsync(int id);

    Task<CategoryDto> CreateAsync(CreateCategoryDto dto, string userId);

    Task<CategoryDto> UpdateAsync(int id, UpdateCategoryDto dto, string userId);

    Task DeleteAsync(int id);
}
