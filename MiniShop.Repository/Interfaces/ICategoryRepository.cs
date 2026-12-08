
using MiniShop.Models.DTOs;

namespace MiniShop.Repository.Interfaces;

public interface ICategoryRepository
{
    Task<List<CategoryDto>> GetAllAsync();

    Task<CategoryDto?> GetByIdAsync(int categoryId);

    Task<bool> ExistsByNameAsync(string categoryName, int? excludeId = null);

    Task<bool> HasProductsAsync(int categoryId);

    Task<int> CreateAsync(string categoryName, string userId);

    Task UpdateAsync(int categoryId, string categoryName, string userId);

    Task DeleteAsync(int categoryId);
}
