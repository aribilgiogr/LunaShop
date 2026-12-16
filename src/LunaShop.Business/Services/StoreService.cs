using LunaShop.Core.Abstracts.IServices;
using LunaShop.Core.Concretes.DTOs.Products;
using LunaShop.Core.Concretes.Entities;
using Microsoft.EntityFrameworkCore;
using Utils.Data.UnitOfWorks;

namespace LunaShop.Business.Services;

public class StoreService : IStoreService
{
    private readonly IUnitOfWork unitOfWork;

    public StoreService(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public IEnumerable<ProductListItemDto> GetProducts()
    {
        var repo = unitOfWork.GetRepository<Product>();
        var products = repo.Query()
            .Include("Brand")
            .Include("Category")
            .Include("Images")
            .ToList();
        return products.Select(p => new ProductListItemDto()
        {
            Id = p.Id.ToString(),
            Name = p.Name,
            Slug = p.Slug,
            CoverImageUrl = p.Images.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.ImageUrl,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            Sku = p.Sku,
            BrandId = p.BrandId.ToString(),
            BrandName = p.Brand.Name,
            CategoryId = p.CategoryId.ToString(),
            CategoryName = p.Category.Name
        });
    }
}
