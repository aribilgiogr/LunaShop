using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class ProductImage : BaseEntity
{
    public string ImageUrl { get; set; } = null!;
    public int DisplayOrder { get; set; }

    public string ProductId { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}