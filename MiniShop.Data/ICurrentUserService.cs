namespace MiniShop.Data;

public interface ICurrentUserService
{
    string GetUserIdOrSystem();
}