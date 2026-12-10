using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Models.DTOs;
using MiniShop.Service.Interfaces;

namespace MiniShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _service;

    public ProfileController(IProfileService service) => _service = service;

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<ProfileDto>> GetProfile()
        => Ok(await _service.GetProfileAsync(UserId));

    [HttpPut]
    public async Task<ActionResult<ProfileDto>> UpdateProfile(
        UpdateProfileDto dto)
        => Ok(await _service.UpdateProfileAsync(UserId, dto));

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordDto dto)
    {
        await _service.ChangePasswordAsync(UserId, dto);

        return Ok(new
        {
            message = "Password updated successfully."
        });
    }
}