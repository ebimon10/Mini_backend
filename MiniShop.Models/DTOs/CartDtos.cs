using System.ComponentModel.DataAnnotations;

namespace MiniShop.Models.DTOs;

public class AddToCartDto
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    [Range(1, 100)]
    public int Quantity { get; set; }
}

public class CartItemDto
{
    public int CartItemId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }

    public string? PrimaryImagePath { get; set; }
}

public class CartSummaryDto
{
    public List<CartItemDto> Items { get; set; } = new();

    public decimal GrandTotal { get; set; }
}