using Microsoft.Data.SqlClient;
using MiniShop.Models.DTOs;
using MiniShop.Repository.Interfaces;
using MiniShop.Service.Exceptions;
using MiniShop.Service.Interfaces;

namespace MiniShop.Service.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repo;

    public OrderService(IOrderRepository repo) => _repo = repo;

    public async Task<OrderDto> PlaceOrderAsync(string userId)
    {
        try
        {
            var orderId = await _repo.PlaceFromCartAsync(userId);

            return await _repo.GetByIdAsync(orderId)
                ?? throw new NotFoundException($"Order {orderId} not found.");
        }
        catch (SqlException ex) when (
            ex.Message.Contains("Cart is empty", StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException("Cannot place an order with an empty cart.");
        }
    }

    public Task<List<OrderDto>> GetMyOrdersAsync(string userId)
        => _repo.GetOrdersAsync(userId, null);

    public Task<List<OrderDto>> GetAllOrdersAsync(string? status)
        => _repo.GetOrdersAsync(null, status);

    public async Task<OrderDto> ApproveAsync(
        int orderId,
        string adminUserId,
        OrderDecisionDto dto)
    {
        var order = await _repo.GetByIdAsync(orderId)
            ?? throw new NotFoundException($"Order {orderId} not found.");

        if (order.Status != "PendingApproval")
            throw new BadRequestException("Only PendingApproval orders can be approved.");

        await _repo.ApproveAsync(orderId, adminUserId, dto.Remarks?.Trim());

        return (await _repo.GetByIdAsync(orderId))!;
    }

    public async Task<OrderDto> RejectAsync(
        int orderId,
        string adminUserId,
        OrderDecisionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Remarks))
            throw new BadRequestException("Remarks are required when rejecting an order.");

        var order = await _repo.GetByIdAsync(orderId)
            ?? throw new NotFoundException($"Order {orderId} not found.");

        if (order.Status != "PendingApproval")
            throw new BadRequestException("Only PendingApproval orders can be rejected.");

        await _repo.RejectAsync(orderId, adminUserId, dto.Remarks.Trim());

        return (await _repo.GetByIdAsync(orderId))!;
    }
}