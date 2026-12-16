using LunaShop.Core.Concretes.DTOs.Products;

namespace LunaShop.Core.Abstracts.IServices;

public interface IStoreService
{
    IEnumerable<ProductListItemDto> GetProducts();
}
