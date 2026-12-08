
using MiniShop.Models.DTOs;
using MiniShop.Repository.Interfaces;
using MiniShop.Service.Exceptions;
using MiniShop.Service.Interfaces;

namespace MiniShop.Service.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;

    public CategoryService(ICategoryRepository repo)
    {
        _repo = repo;
    }

    public Task<List<CategoryDto>> GetAllAsync()
        => _repo.GetAllAsync();

    public async Task<CategoryDto> GetByIdAsync(int id)
        => await _repo.GetByIdAsync(id)
           ?? throw new NotFoundException($"Category {id} not found.");

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto, string userId)
    {
        var name = dto.CategoryName.Trim();

        if (await _repo.ExistsByNameAsync(name))
            throw new ConflictException($"Category '{name}' already exists.");

        var id = await _repo.CreateAsync(name, userId);

        return new CategoryDto
        {
            CategoryId = id,
            CategoryName = name
        };
    }

    public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryDto dto, string userId)
    {
        _ = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Category {id} not found.");

        var name = dto.CategoryName.Trim();

        if (await _repo.ExistsByNameAsync(name, id))
            throw new ConflictException($"Category '{name}' already exists.");

        await _repo.UpdateAsync(id, name, userId);

        return new CategoryDto
        {
            CategoryId = id,
            CategoryName = name
        };
    }

    public async Task DeleteAsync(int id)
    {
        _ = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Category {id} not found.");

        if (await _repo.HasProductsAsync(id))
            throw new ConflictException("Cannot delete a category that still has products.");

        await _repo.DeleteAsync(id);
    }
}
