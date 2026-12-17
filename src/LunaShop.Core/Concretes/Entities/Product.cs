using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Sku { get; set; } = null!;
    public string BrandId { get; set; } = null!;
    public virtual Brand Brand { get; set; } = null!;
    public string CategoryId { get; set; } = null!;
    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<ProductAttribute> Attributes { get; set; } = [];
    public virtual ICollection<ProductImage> Images { get; set; } = [];
    public virtual ICollection<ProductReview> Reviews { get; set; } = [];
    public virtual ICollection<CartItem> CartItems { get; set; } = [];
    public virtual ICollection<OrderItem> OrderItems { get; set; } = [];
}