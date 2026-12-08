
using MiniShop.Models.DTOs;

namespace MiniShop.Service.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterUserAsync(RegisterRequestDto dto);

    Task<AuthResponseDto> RegisterAdminAsync(RegisterAdminRequestDto dto);

    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
}
