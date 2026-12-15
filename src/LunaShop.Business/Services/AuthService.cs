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

    public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IUnitOfWork unitOfWork)
    {
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.unitOfWork = unitOfWork;
    }

    public Task<ProfileDto?> GetProfileAsync(ClaimsPrincipal user)
    {
        throw new NotImplementedException();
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

