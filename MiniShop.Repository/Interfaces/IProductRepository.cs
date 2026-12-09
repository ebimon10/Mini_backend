using MiniShop.Models.DTOs;
using MiniShop.Models.Entities;

namespace MiniShop.Repository.Interfaces;

public interface IProductRepository
{
    Task<List<ProductDto>> GetAllAsync(int? categoryId);

    Task<ProductDto?> GetByIdAsync(int productId);

    Task<Product?> FindEntityAsync(int productId);

    Task<Product> CreateAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<ProductImage> AddImageAsync(ProductImage image);

    Task<ProductImage?> FindImageAsync(int productId, int imageId);

    Task DeleteImageAsync(ProductImage image);
}