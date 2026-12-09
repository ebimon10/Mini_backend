using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Models.DTOs;
using MiniShop.Service.Interfaces;

namespace MiniShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
        => _service = service;

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost]
    [Authorize(Roles = "User")]
    public async Task<ActionResult<OrderDto>> PlaceOrder()
    {
        var order = await _service.PlaceOrderAsync(UserId);

        return StatusCode(StatusCodes.Status201Created, order);
    }

    [HttpGet("my")]
    [Authorize(Roles = "User")]
    public async Task<ActionResult<List<OrderDto>>> GetMyOrders()
        => Ok(await _service.GetMyOrdersAsync(UserId));

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<OrderDto>>> GetAllOrders(
        [FromQuery] string? status)
        => Ok(await _service.GetAllOrdersAsync(status));

    [HttpPut("{id:int}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OrderDto>> Approve(
        int id,
        OrderDecisionDto dto)
        => Ok(await _service.ApproveAsync(id, UserId, dto));

    [HttpPut("{id:int}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OrderDto>> Reject(
        int id,
        OrderDecisionDto dto)
        => Ok(await _service.RejectAsync(id, UserId, dto));
}