
using MiniShop.Models.Entities;

namespace MiniShop.Service.Interfaces;

public interface IJwtService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(ApplicationUser user, string role);
}
