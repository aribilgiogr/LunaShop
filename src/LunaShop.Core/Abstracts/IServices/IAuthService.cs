using System.Security.Claims;
using LunaShop.Core.Concretes.DTOs.Auth;
using Utils.Models;

namespace LunaShop.Core.Abstracts.IServices;

public interface IAuthService
{
    Task<Reply> LoginAsync(LoginDto dto);
    Task<Reply> RegisterAsync(RegisterDto dto);
    Task<ProfileDto?> GetProfileAsync(ClaimsPrincipal user);
    Task LogoutAsync();
}

