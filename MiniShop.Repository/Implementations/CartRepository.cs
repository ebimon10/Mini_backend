using Microsoft.EntityFrameworkCore;
using MiniShop.Data;
using MiniShop.Models.DTOs;
using MiniShop.Models.Entities;
using MiniShop.Repository.Interfaces;

namespace MiniShop.Repository.Implementations;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _db;

    public CartRepository(AppDbContext db) => _db = db;

    public Task<List<CartItemDto>> GetByUserIdAsync(string userId)
        => _db.Database
            .SqlQuery<CartItemDto>($"EXEC usp_CartItems_GetByUserId @UserId={userId}")
            .ToListAsync();

    public Task<CartItem?> FindItemAsync(string userId, int productId)
        => _db.CartItems.FirstOrDefaultAsync(
            c => c.UserId == userId && c.ProductId == productId
        );

    public Task<CartItem?> FindByIdAsync(int cartItemId, string userId)
        => _db.CartItems.FirstOrDefaultAsync(
            c => c.CartItemId == cartItemId && c.UserId == userId
        );

    public async Task AddOrIncrementAsync(CartItem item)
    {
        if (item.CartItemId == 0)
            _db.CartItems.Add(item);
        else
            _db.CartItems.Update(item);

        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(CartItem item)
    {
        _db.CartItems.Update(item);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(CartItem item)
    {
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
    }
}