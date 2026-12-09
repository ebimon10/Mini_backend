using Microsoft.AspNetCore.Http;
using MiniShop.Models.DTOs;
using MiniShop.Models.Entities;
using MiniShop.Repository.Interfaces;
using MiniShop.Service.Exceptions;
using MiniShop.Service.Interfaces;

namespace MiniShop.Service.Implementations;

public class ProductService : IProductService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp"
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private readonly IProductRepository _repo;
    private readonly ICategoryRepository _categoryRepo;

    public ProductService(IProductRepository repo, ICategoryRepository categoryRepo)
    {
        _repo = repo;
        _categoryRepo = categoryRepo;
    }

    public Task<List<ProductDto>> GetAllAsync(int? categoryId)
        => _repo.GetAllAsync(categoryId);

    public async Task<ProductDto> GetByIdAsync(int id)
        => await _repo.GetByIdAsync(id)
           ?? throw new NotFoundException($"Product {id} not found.");

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        _ = await _categoryRepo.GetByIdAsync(dto.CategoryId)
            ?? throw new NotFoundException($"Category {dto.CategoryId} not found.");

        var entity = new Product
        {
            CategoryId = dto.CategoryId,
            ProductName = dto.ProductName.Trim(),
            ProductDescription = dto.ProductDescription.Trim(),
            Price = dto.Price
        };

        var created = await _repo.CreateAsync(entity);

        return await GetByIdAsync(created.ProductId);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto)
    {
        var entity = await _repo.FindEntityAsync(id)
            ?? throw new NotFoundException($"Product {id} not found.");

        _ = await _categoryRepo.GetByIdAsync(dto.CategoryId)
            ?? throw new NotFoundException($"Category {dto.CategoryId} not found.");

        entity.CategoryId = dto.CategoryId;
        entity.ProductName = dto.ProductName.Trim();
        entity.ProductDescription = dto.ProductDescription.Trim();
        entity.Price = dto.Price;

        await _repo.UpdateAsync(entity);

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id, string webRootPath)
    {
        var entity = await _repo.FindEntityAsync(id)
            ?? throw new NotFoundException($"Product {id} not found.");

        foreach (var img in entity.Images)
        {
            DeletePhysicalFile(webRootPath, img.ImagePath);
        }

        await _repo.DeleteAsync(entity);
    }

    public async Task<List<ProductImageDto>> UploadImagesAsync(
        int productId,
        IFormFileCollection files,
        string webRootPath)
    {
        _ = await _repo.FindEntityAsync(productId)
            ?? throw new NotFoundException($"Product {productId} not found.");

        if (files.Count == 0)
            throw new BadRequestException("At least one image file is required.");

        var folder = Path.Combine(webRootPath, "images", "products");

        Directory.CreateDirectory(folder);

        var uploaded = new List<ProductImageDto>();

        foreach (var file in files)
        {
            var ext = Path.GetExtension(file.FileName);

            if (!AllowedExtensions.Contains(ext) ||
                !AllowedContentTypes.Contains(file.ContentType))
            {
                throw new BadRequestException(
                    $"File '{file.FileName}' is not a supported image (.jpg, .jpeg, .png, .webp)."
                );
            }

            if (file.Length <= 0 || file.Length > MaxFileSizeBytes)
            {
                throw new BadRequestException(
                    $"File '{file.FileName}' must be between 1 byte and 5 MB."
                );
            }

            var fileName = $"{Guid.NewGuid()}{ext.ToLowerInvariant()}";
            var fullPath = Path.Combine(folder, fileName);

            await using var stream = File.Create(fullPath);

            await file.CopyToAsync(stream);

            var relativePath = $"/images/products/{fileName}";

            var saved = await _repo.AddImageAsync(new ProductImage
            {
                ProductId = productId,
                ImagePath = relativePath
            });

            uploaded.Add(new ProductImageDto
            {
                ProductImageId = saved.ProductImageId,
                ProductId = productId,
                ImagePath = saved.ImagePath
            });
        }

        return uploaded;
    }

    public async Task DeleteImageAsync(int productId, int imageId, string webRootPath)
    {
        var img = await _repo.FindImageAsync(productId, imageId)
            ?? throw new NotFoundException($"Image {imageId} not found.");

        DeletePhysicalFile(webRootPath, img.ImagePath);

        await _repo.DeleteImageAsync(img);
    }

    private static void DeletePhysicalFile(string webRootPath, string relativePath)
    {
        var trimmed = relativePath.TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.Combine(webRootPath, trimmed);

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}