using MiniShop.Models.DTOs;

namespace MiniShop.Service.Interfaces;

public interface IProfileService
{
    Task<ProfileDto> GetProfileAsync(string userId);

    Task<ProfileDto> UpdateProfileAsync(
        string userId,
        UpdateProfileDto dto
    );

    Task ChangePasswordAsync(
        string userId,
        ChangePasswordDto dto
    );
}