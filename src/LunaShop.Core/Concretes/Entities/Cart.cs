using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class Cart : BaseEntity
{
    public string CustomerId { get; set; } = null!;
    public virtual Customer Customer { get; set; } = null!;
    public virtual ICollection<CartItem> Items { get; set; } = [];
}