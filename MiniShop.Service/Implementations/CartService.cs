using MiniShop.Models.DTOs;
using MiniShop.Models.Entities;
using MiniShop.Repository.Interfaces;
using MiniShop.Service.Exceptions;
using MiniShop.Service.Interfaces;

namespace MiniShop.Service.Implementations;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepo;
    private readonly IProductRepository _productRepo;

    public CartService(ICartRepository cartRepo, IProductRepository productRepo)
    {
        _cartRepo = cartRepo;
        _productRepo = productRepo;
    }

    public async Task<CartSummaryDto> GetCartAsync(string userId)
    {
        var items = await _cartRepo.GetByUserIdAsync(userId);

        return new CartSummaryDto
        {
            Items = items,
            GrandTotal = items.Sum(i => i.LineTotal)
        };
    }

    public async Task<CartSummaryDto> AddItemAsync(string userId, AddToCartDto dto)
    {
        _ = await _productRepo.FindEntityAsync(dto.ProductId)
            ?? throw new NotFoundException($"Product {dto.ProductId} not found.");

        var existing = await _cartRepo.FindItemAsync(userId, dto.ProductId);

        if (existing is null)
        {
            await _cartRepo.AddOrIncrementAsync(new CartItem
            {
                UserId = userId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            });
        }
        else
        {
            existing.Quantity += dto.Quantity;

            await _cartRepo.AddOrIncrementAsync(existing);
        }

        return await GetCartAsync(userId);
    }

    public async Task<CartSummaryDto> UpdateItemAsync(
        string userId,
        int cartItemId,
        UpdateCartItemDto dto)
    {
        var item = await _cartRepo.FindByIdAsync(cartItemId, userId)
            ?? throw new NotFoundException("Cart item not found.");

        item.Quantity = dto.Quantity;

        await _cartRepo.UpdateAsync(item);

        return await GetCartAsync(userId);
    }

    public async Task<CartSummaryDto> RemoveItemAsync(string userId, int cartItemId)
    {
        var item = await _cartRepo.FindByIdAsync(cartItemId, userId)
            ?? throw new NotFoundException("Cart item not found.");

        await _cartRepo.DeleteAsync(item);

        return await GetCartAsync(userId);
    }
}