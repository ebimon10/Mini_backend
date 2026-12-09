using MiniShop.Models.DTOs;

namespace MiniShop.Service.Interfaces;

public interface IOrderService
{
    Task<OrderDto> PlaceOrderAsync(string userId);

    Task<List<OrderDto>> GetMyOrdersAsync(string userId);

    Task<List<OrderDto>> GetAllOrdersAsync(string? status);

    Task<OrderDto> ApproveAsync(int orderId, string adminUserId, OrderDecisionDto dto);

    Task<OrderDto> RejectAsync(int orderId, string adminUserId, OrderDecisionDto dto);
}