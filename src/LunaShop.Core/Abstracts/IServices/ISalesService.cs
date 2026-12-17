using System.Security.Claims;
using LunaShop.Core.Concretes.DTOs.Sales;

namespace LunaShop.Core.Abstracts.IServices;

public interface ISalesService
{
    Task AddToCartAsync(ClaimsPrincipal user,string productId, int qty = 1);
    Task RemoveFromCartAsync(ClaimsPrincipal user,string productId, bool removeAll = false);
    Task<CartDto> GetCartAsync(ClaimsPrincipal user);
}
