using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class ProductAttribute : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Value { get; set; } = null!;
    public int DisplayOrder { get; set; }

    public string ProductId { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}

