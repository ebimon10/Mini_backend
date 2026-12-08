
using Microsoft.EntityFrameworkCore;
using MiniShop.Data;
using MiniShop.Models.DTOs;
using MiniShop.Repository.Interfaces;

namespace MiniShop.Repository.Implementations;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;

    public CategoryRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<CategoryDto>> GetAllAsync()
        => _db.Database
            .SqlQuery<CategoryDto>($"EXEC usp_Categories_GetAll")
            .ToListAsync();

    public async Task<CategoryDto?> GetByIdAsync(int categoryId)
    {
        var results = await _db.Database
            .SqlQuery<CategoryDto>($"EXEC usp_Categories_GetById @CategoryId={categoryId}")
            .ToListAsync();

        return results.FirstOrDefault();
    }

    public Task<bool> ExistsByNameAsync(string categoryName, int? excludeId = null)
        => _db.Categories.AnyAsync(c =>
            c.CategoryName == categoryName &&
            (excludeId == null || c.CategoryId != excludeId));

    public Task<bool> HasProductsAsync(int categoryId)
        => _db.Products.AnyAsync(p => p.CategoryId == categoryId);

    public async Task<int> CreateAsync(string categoryName, string userId)
    {
        var ids = await _db.Database
            .SqlQuery<int>($"EXEC usp_Categories_Create @CategoryName={categoryName}, @UserId={userId}")
            .ToListAsync();

        return ids.First();
    }

    public Task UpdateAsync(int categoryId, string categoryName, string userId)
        => _db.Database.ExecuteSqlAsync(
            $"EXEC usp_Categories_Update @CategoryId={categoryId}, @CategoryName={categoryName}, @UserId={userId}");

    public Task DeleteAsync(int categoryId)
        => _db.Database.ExecuteSqlAsync(
            $"EXEC usp_Categories_Delete @CategoryId={categoryId}");
}
