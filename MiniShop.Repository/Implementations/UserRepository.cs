
using Microsoft.AspNetCore.Identity;
using MiniShop.Models.Entities;
using MiniShop.Repository.Interfaces;

namespace MiniShop.Repository.Implementations;

public class UserRepository : IUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public Task<ApplicationUser?> FindByEmailAsync(string email)
        => _userManager.FindByEmailAsync(email);

    public Task<ApplicationUser?> FindByIdAsync(string userId)
        => _userManager.FindByIdAsync(userId);

    public Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password)
        => _userManager.CreateAsync(user, password);

    public Task<bool> CheckPasswordAsync(ApplicationUser user, string password)
        => _userManager.CheckPasswordAsync(user, password);

    public Task<IList<string>> GetRolesAsync(ApplicationUser user)
        => _userManager.GetRolesAsync(user);

    public Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string roleName)
        => _userManager.AddToRoleAsync(user, roleName);

    public Task<IdentityResult> UpdateUserAsync(ApplicationUser user)
        => _userManager.UpdateAsync(user);

    public Task<IdentityResult> ChangePasswordAsync(
        ApplicationUser user,
        string currentPassword,
        string newPassword)
        => _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
}
