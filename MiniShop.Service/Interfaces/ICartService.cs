using MiniShop.Models.DTOs;

namespace MiniShop.Service.Interfaces;

public interface ICartService
{
    Task<CartSummaryDto> GetCartAsync(string userId);

    Task<CartSummaryDto> AddItemAsync(string userId, AddToCartDto dto);

    Task<CartSummaryDto> UpdateItemAsync(string userId, int cartItemId, UpdateCartItemDto dto);

    Task<CartSummaryDto> RemoveItemAsync(string userId, int cartItemId);
}