using MiniShop.Models.DTOs;
using MiniShop.Repository.Interfaces;
using MiniShop.Service.Exceptions;
using MiniShop.Service.Interfaces;

namespace MiniShop.Service.Implementations;

public class ProfileService : IProfileService
{
    private readonly IUserRepository _userRepo;
    private readonly IEncryptionService _encryption;

    public ProfileService(
        IUserRepository userRepo,
        IEncryptionService encryption)
    {
        _userRepo = userRepo;
        _encryption = encryption;
    }

    public async Task<ProfileDto> GetProfileAsync(string userId)
    {
        var user = await _userRepo.FindByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        var roles = await _userRepo.GetRolesAsync(user);

        return new ProfileDto
        {
            UserId = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            Phone = string.IsNullOrEmpty(user.EncryptedPhone)
                ? string.Empty
                : _encryption.Decrypt(user.EncryptedPhone),
            Address = user.Address,
            Role = roles.FirstOrDefault() ?? "User"
        };
    }

    public async Task<ProfileDto> UpdateProfileAsync(
        string userId,
        UpdateProfileDto dto)
    {
        var user = await _userRepo.FindByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        user.FullName = dto.FullName.Trim();
        user.Address = dto.Address.Trim();
        user.EncryptedPhone = _encryption.Encrypt(dto.Phone.Trim());

        var result = await _userRepo.UpdateUserAsync(user);

        if (!result.Succeeded)
            throw new BadRequestException(
                string.Join("; ", result.Errors.Select(e => e.Description))
            );

        return await GetProfileAsync(userId);
    }

    public async Task ChangePasswordAsync(
        string userId,
        ChangePasswordDto dto)
    {
        var user = await _userRepo.FindByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        var result = await _userRepo.ChangePasswordAsync(
            user,
            dto.CurrentPassword,
            dto.NewPassword
        );

        if (!result.Succeeded)
            throw new BadRequestException(
                string.Join("; ", result.Errors.Select(e => e.Description))
            );
    }
}