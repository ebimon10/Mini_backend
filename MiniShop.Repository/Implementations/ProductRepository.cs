using Microsoft.EntityFrameworkCore;
using MiniShop.Data;
using MiniShop.Models.DTOs;
using MiniShop.Models.Entities;
using MiniShop.Repository.Interfaces;

namespace MiniShop.Repository.Implementations;

internal class ProductFlatRow
{
    public int ProductId { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string ProductDescription { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int? ProductImageId { get; set; }

    public string? ImagePath { get; set; }
}

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;

    public ProductRepository(AppDbContext db) => _db = db;

    public async Task<List<ProductDto>> GetAllAsync(int? categoryId)
    {
        var rows = await _db.Database
            .SqlQuery<ProductFlatRow>($"EXEC usp_Products_GetAll @CategoryId={categoryId}")
            .ToListAsync();

        return GroupRows(rows);
    }

    public async Task<ProductDto?> GetByIdAsync(int productId)
    {
        var rows = await _db.Database
            .SqlQuery<ProductFlatRow>($"EXEC usp_Products_GetById @ProductId={productId}")
            .ToListAsync();

        return GroupRows(rows).FirstOrDefault();
    }

    public Task<Product?> FindEntityAsync(int productId)
        => _db.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.ProductId == productId);

    public async Task<Product> CreateAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
    }

    public async Task<ProductImage> AddImageAsync(ProductImage image)
    {
        _db.ProductImages.Add(image);
        await _db.SaveChangesAsync();

        return image;
    }

    public Task<ProductImage?> FindImageAsync(int productId, int imageId)
        => _db.ProductImages.FirstOrDefaultAsync(
            i => i.ProductId == productId && i.ProductImageId == imageId
        );

    public async Task DeleteImageAsync(ProductImage image)
    {
        _db.ProductImages.Remove(image);
        await _db.SaveChangesAsync();
    }

    private static List<ProductDto> GroupRows(List<ProductFlatRow> rows)
    {
        return rows.GroupBy(r => r.ProductId).Select(g =>
        {
            var first = g.First();

            return new ProductDto
            {
                ProductId = first.ProductId,
                CategoryId = first.CategoryId,
                CategoryName = first.CategoryName,
                ProductName = first.ProductName,
                ProductDescription = first.ProductDescription,
                Price = first.Price,

                Images = g.Where(x => x.ProductImageId.HasValue)
                    .Select(x => new ProductImageDto
                    {
                        ProductImageId = x.ProductImageId!.Value,
                        ProductId = first.ProductId,
                        ImagePath = x.ImagePath!
                    }).ToList()
            };
        }).ToList();
    }
}