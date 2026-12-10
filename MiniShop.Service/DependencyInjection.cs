using Microsoft.Extensions.DependencyInjection;
using MiniShop.Service.Implementations;
using MiniShop.Service.Interfaces;

namespace MiniShop.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddSingleton<IEncryptionService, EncryptionService>();
        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }
}