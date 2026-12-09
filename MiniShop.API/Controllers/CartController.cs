using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Models.DTOs;
using MiniShop.Service.Interfaces;

namespace MiniShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "User")]
public class CartController : ControllerBase
{
    private readonly ICartService _service;

    public CartController(ICartService service)
        => _service = service;

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<CartSummaryDto>> GetCart()
        => Ok(await _service.GetCartAsync(UserId));

    [HttpPost("items")]
    public async Task<ActionResult<CartSummaryDto>> AddItem(AddToCartDto dto)
        => Ok(await _service.AddItemAsync(UserId, dto));

    [HttpPut("items/{cartItemId:int}")]
    public async Task<ActionResult<CartSummaryDto>> UpdateItem(
        int cartItemId,
        UpdateCartItemDto dto)
        => Ok(await _service.UpdateItemAsync(UserId, cartItemId, dto));

    [HttpDelete("items/{cartItemId:int}")]
    public async Task<ActionResult<CartSummaryDto>> RemoveItem(int cartItemId)
        => Ok(await _service.RemoveItemAsync(UserId, cartItemId));
}