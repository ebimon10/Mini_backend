using Microsoft.EntityFrameworkCore;
using MiniShop.Data;
using MiniShop.Models.DTOs;
using MiniShop.Repository.Interfaces;

namespace MiniShop.Repository.Implementations;

internal class OrderFlatRow
{
    public int OrderId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string? AdminRemarks { get; set; }

    public DateTime CreatedOn { get; set; }

    public int OrderItemId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }
}

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;

    public OrderRepository(AppDbContext db) => _db = db;

    public async Task<int> PlaceFromCartAsync(string userId)
    {
        var ids = await _db.Database
            .SqlQuery<int>($"EXEC usp_Orders_PlaceFromCart @UserId={userId}")
            .ToListAsync();

        return ids.First();
    }

    public Task ApproveAsync(int orderId, string adminUserId, string? remarks)
        => _db.Database.ExecuteSqlAsync(
            $"EXEC usp_Orders_Approve @OrderId={orderId}, @AdminUserId={adminUserId}, @Remarks={remarks}"
        );

    public Task RejectAsync(int orderId, string adminUserId, string remarks)
        => _db.Database.ExecuteSqlAsync(
            $"EXEC usp_Orders_Reject @OrderId={orderId}, @AdminUserId={adminUserId}, @Remarks={remarks}"
        );

    public async Task<List<OrderDto>> GetOrdersAsync(string? userId, string? status)
    {
        var rows = await _db.Database
            .SqlQuery<OrderFlatRow>(
                $"EXEC usp_Orders_GetWithItems @UserId={userId}, @Status={status}"
            )
            .ToListAsync();

        return rows.GroupBy(r => r.OrderId).Select(g =>
        {
            var first = g.First();

            return new OrderDto
            {
                OrderId = first.OrderId,
                UserId = first.UserId,
                CustomerName = first.CustomerName,
                CustomerEmail = first.CustomerEmail,
                Status = first.Status,
                TotalAmount = first.TotalAmount,
                AdminRemarks = first.AdminRemarks,
                CreatedOn = first.CreatedOn,

                Items = g.Select(x => new OrderItemDto
                {
                    OrderItemId = x.OrderItemId,
                    ProductId = x.ProductId,
                    ProductName = x.ProductName,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    LineTotal = x.LineTotal
                }).ToList()
            };
        }).ToList();
    }

    public async Task<OrderDto?> GetByIdAsync(int orderId)
    {
        var all = await GetOrdersAsync(null, null);

        return all.FirstOrDefault(o => o.OrderId == orderId);
    }
}