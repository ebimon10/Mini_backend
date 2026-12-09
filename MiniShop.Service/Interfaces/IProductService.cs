using Microsoft.AspNetCore.Http;
using MiniShop.Models.DTOs;

namespace MiniShop.Service.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(int? categoryId);

    Task<ProductDto> GetByIdAsync(int id);

    Task<ProductDto> CreateAsync(CreateProductDto dto);

    Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto);

    Task DeleteAsync(int id, string webRootPath);

    Task<List<ProductImageDto>> UploadImagesAsync(
        int productId,
        IFormFileCollection files,
        string webRootPath
    );

    Task DeleteImageAsync(int productId, int imageId, string webRootPath);
}