
using Microsoft.Extensions.Configuration;
using MiniShop.Models.DTOs;
using MiniShop.Models.Entities;
using MiniShop.Repository.Interfaces;
using MiniShop.Service.Exceptions;
using MiniShop.Service.Interfaces;

namespace MiniShop.Service.Implementations;



public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IJwtService _jwtService;
    private readonly IEncryptionService _encryptionService;
    private readonly IConfiguration _config;

    public AuthService(
        IUserRepository userRepo,
        IJwtService jwtService,
        IEncryptionService encryptionService,
        IConfiguration config)
    {
        _userRepo = userRepo;
        _jwtService = jwtService;
        _encryptionService = encryptionService;
        _config = config;
    }

    public Task<AuthResponseDto> RegisterUserAsync(RegisterRequestDto dto)
        => RegisterInternalAsync(dto, "User");

    public Task<AuthResponseDto> RegisterAdminAsync(RegisterAdminRequestDto dto)
    {
        var expectedKey = _config["AdminInviteKey"];

        if (string.IsNullOrWhiteSpace(expectedKey) || dto.AdminInviteKey != expectedKey)
            throw new ForbiddenException("Invalid admin invite key.");

        return RegisterInternalAsync(dto, "Admin");
    }

    private async Task<AuthResponseDto> RegisterInternalAsync(RegisterRequestDto dto, string role)
    {
        if (await _userRepo.FindByEmailAsync(dto.Email) is not null)
            throw new ConflictException("An account with this email already exists.");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName.Trim(),
            Address = dto.Address.Trim(),
            EncryptedPhone = _encryptionService.Encrypt(dto.Phone.Trim()) // Encrypted with AES-256-GCM in Chapter 8
        };

        var createResult = await _userRepo.CreateUserAsync(user, dto.Password);

        if (!createResult.Succeeded)
            throw new BadRequestException(
                string.Join("; ", createResult.Errors.Select(e => e.Description)));

        var roleResult = await _userRepo.AddToRoleAsync(user, role);

        if (!roleResult.Succeeded)
            throw new BadRequestException(
                string.Join("; ", roleResult.Errors.Select(e => e.Description)));

        var (token, expires) = _jwtService.CreateToken(user, role);

        return new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            Role = role,
            ExpiresAtUtc = expires
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await _userRepo.FindByEmailAsync(dto.Email);

        if (user is null || !await _userRepo.CheckPasswordAsync(user, dto.Password))
            throw new UnauthorizedException("Invalid email or password.");

        var roles = await _userRepo.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "User";

        var (token, expires) = _jwtService.CreateToken(user, role);

        return new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            Role = role,
            ExpiresAtUtc = expires
        };
    }
}
