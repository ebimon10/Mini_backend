using System.ComponentModel.DataAnnotations;

namespace MiniShop.Models.DTOs;

public class ProductImageDto
{
    public int ProductImageId { get; set; }

    public int ProductId { get; set; }

    public string ImagePath { get; set; } = string.Empty;
}

public class ProductDto
{
    public int ProductId { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string ProductDescription { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public List<ProductImageDto> Images { get; set; } = new();
}

public class CreateProductDto
{
    [Required]
    public int CategoryId { get; set; }

    [Required, MaxLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string ProductDescription { get; set; } = string.Empty;

    [Range(0.01, 9999999.99)]
    public decimal Price { get; set; }
}

public class UpdateProductDto : CreateProductDto
{
}