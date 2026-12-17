using LunaShop.Business.Services;
using LunaShop.Core.Abstracts.IServices;
using LunaShop.Core.Concretes.Entities;
using LunaShop.Data.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Utils.Extensions;

namespace LunaShop.Business;

public static class IOC
{
    public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ShopContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("shop_data")));

        services.AddIdentity<AppUser, IdentityRole>()
            .AddEntityFrameworkStores<ShopContext>()
            .AddDefaultTokenProviders();

        services.AddUnitOfWork<ShopContext>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IStoreService, StoreService>();
        services.AddScoped<ISalesService, SalesService>();
        return services;
    }
}

