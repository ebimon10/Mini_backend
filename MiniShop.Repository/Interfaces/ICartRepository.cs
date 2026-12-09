using MiniShop.Models.DTOs;
using MiniShop.Models.Entities;

namespace MiniShop.Repository.Interfaces;

public interface ICartRepository
{
    Task<List<CartItemDto>> GetByUserIdAsync(string userId);

    Task<CartItem?> FindItemAsync(string userId, int productId);

    Task<CartItem?> FindByIdAsync(int cartItemId, string userId);

    Task AddOrIncrementAsync(CartItem item);

    Task UpdateAsync(CartItem item);

    Task DeleteAsync(CartItem item);
}