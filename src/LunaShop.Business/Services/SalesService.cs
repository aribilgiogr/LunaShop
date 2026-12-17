using System;
using System.Security.Claims;
using LunaShop.Core.Abstracts.IServices;
using LunaShop.Core.Concretes.DTOs.Sales;
using LunaShop.Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Utils.Data.UnitOfWorks;

namespace LunaShop.Business.Services;

public class SalesService : ISalesService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly UserManager<AppUser> userManager;

    public SalesService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
    {
        this.unitOfWork = unitOfWork;
        this.userManager = userManager;
    }

    private async Task<Cart> GetCurrentCartAsync(ClaimsPrincipal user)
    {
        var customer = await userManager.GetUserAsync(user);
        var repo = unitOfWork.GetRepository<Cart>();
        var cart = await repo.Query()
                             .Include(c => c.Items)
                             .ThenInclude(i => i.Product)
                             .ThenInclude(p => p.Images)
                             // .Include("Items.Product.Images")
                             .FirstOrDefaultAsync(c => c.CustomerId == customer!.CustomerProfile!.Id);
        if (cart != null)
        {
            return cart;
        }

        cart = new Cart { CustomerId = customer!.CustomerProfile!.Id };
        await repo.CreateAsync(cart);
        await unitOfWork.CommitAsync();
        return cart;
    }

    public async Task AddToCartAsync(ClaimsPrincipal user, string productId, int qty = 1)
    {
        var repo = unitOfWork.GetRepository<CartItem>();
        var cart = await GetCurrentCartAsync(user);
        var cartItem = await repo.Query().FirstOrDefaultAsync(c => c.CartId == cart.Id && c.ProductId == productId);
        if (cartItem != null)
        {
            cartItem.Quantity += qty;
            cartItem.UpdatedAt = DateTime.UtcNow;
            repo.Update(cartItem);
        }
        else
        {
            cartItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = productId,
                Quantity = qty
            };
            await repo.CreateAsync(cartItem);
        }

        await unitOfWork.CommitAsync();
    }

    public async Task RemoveFromCartAsync(ClaimsPrincipal user, string productId, bool removeAll = false)
    {
        var repo = unitOfWork.GetRepository<CartItem>();
        var cart = await GetCurrentCartAsync(user);
        var cartItem = await repo.Query().FirstOrDefaultAsync(c => c.CartId == cart.Id && c.ProductId == productId);
        if (cartItem != null)
        {
            if (removeAll)
            {
                repo.Delete(cartItem);
            }
            else
            {
                cartItem.Quantity--;
                cartItem.UpdatedAt = DateTime.UtcNow;
                repo.Update(cartItem);
            }

            await unitOfWork.CommitAsync();
        }
    }

    public async Task<CartDto> GetCartAsync(ClaimsPrincipal user)
    {
        var cart = await GetCurrentCartAsync(user);
        return new CartDto
        {
            Items = cart.Items.Select(i => new CartItemDto
            {
                ProductName = i.Product.Name,
                Price = i.Product.Price,
                CoverImageUrl = i.Product.Images.OrderBy(p => p.DisplayOrder).FirstOrDefault()?.ImageUrl,
                ProductSlug = i.Product.Slug,
                Quantity = i.Quantity
            })
        };
    }
}
