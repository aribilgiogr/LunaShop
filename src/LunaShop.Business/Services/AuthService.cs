using System.Security.Claims;
using LunaShop.Core.Abstracts.IServices;
using LunaShop.Core.Concretes.DTOs.Auth;
using LunaShop.Core.Concretes.Entities;
using LunaShop.Core.Concretes.Enums;
using Microsoft.AspNetCore.Identity;
using Utils.Data.UnitOfWorks;
using Utils.Models;

namespace LunaShop.Business.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> userManager;
    private readonly SignInManager<AppUser> signInManager;
    private readonly IUnitOfWork unitOfWork;
    private readonly ISalesService salesService;

    public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IUnitOfWork unitOfWork,
        ISalesService salesService)
    {
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.unitOfWork = unitOfWork;
        this.salesService = salesService;
    }

    public async Task<ProfileDto?> GetProfileAsync(ClaimsPrincipal user)
    {
        if (signInManager.IsSignedIn(user))
        {
            var appUser = await userManager.GetUserAsync(user);
            if (appUser != null)
            {
                var profile = new ProfileDto
                {
                    Id = appUser.Id,
                    DisplayName = $"{appUser.FirstName} {appUser.LastName}",
                    Role = appUser.Role.ToString()
                };

                if (appUser.Role == UserType.Customer && appUser.CustomerProfile != null)
                {
                    var cart = await salesService.GetCartAsync(user);
                    profile.MetaData.Add("DateOfBirth", appUser.CustomerProfile.DateOfBirth);
                    profile.MetaData.Add("Gender", appUser.CustomerProfile.Gender);
                    profile.MetaData.Add("Cart", cart);
                }

                return profile;
            }
        }

        return null;
    }

    public async Task<Reply> LoginAsync(LoginDto dto)
    {
        var result = await signInManager.PasswordSignInAsync(dto.Email, dto.Password, dto.RememberMe, false);

        if (result.Succeeded)
        {
            return Reply.Success();
        }

        return Reply.Fail("E-posta adresi veya parola hatalı!");
    }

    public async Task LogoutAsync() => await signInManager.SignOutAsync();

    public async Task<Reply> RegisterAsync(RegisterDto dto)
    {
        var user = new AppUser
        {
            Email = dto.Email,
            UserName = dto.Email,
            EmailConfirmed = true,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Role = UserType.Customer,
            CustomerProfile = new Customer()
        };

        var result = await userManager.CreateAsync(user, dto.Password);

        if (result.Succeeded)
        {
            return Reply.Success();
        }

        return Reply.Fail(result.Errors.Select(err => err.Description));
    }
}

