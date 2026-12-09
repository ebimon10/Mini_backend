using MiniShop.Models.DTOs;

namespace MiniShop.Repository.Interfaces;

public interface IOrderRepository
{
    Task<int> PlaceFromCartAsync(string userId);

    Task ApproveAsync(int orderId, string adminUserId, string? remarks);

    Task RejectAsync(int orderId, string adminUserId, string remarks);

    Task<List<OrderDto>> GetOrdersAsync(string? userId, string? status);

    Task<OrderDto?> GetByIdAsync(int orderId);
}