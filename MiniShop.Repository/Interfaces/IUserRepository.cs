
using Microsoft.AspNetCore.Identity;
using MiniShop.Models.Entities;

namespace MiniShop.Repository.Interfaces;

public interface IUserRepository
{
    Task<ApplicationUser?> FindByEmailAsync(string email);

    Task<ApplicationUser?> FindByIdAsync(string userId);

    Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password);

    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);

    Task<IList<string>> GetRolesAsync(ApplicationUser user);

    Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string roleName);

    Task<IdentityResult> UpdateUserAsync(ApplicationUser user);

    Task<IdentityResult> ChangePasswordAsync(
        ApplicationUser user,
        string currentPassword,
        string newPassword);
}
