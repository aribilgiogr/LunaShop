using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class CartItem : BaseEntity
{
    public string ProductId { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;

    public string CartId { get; set; } = null!;
    public virtual Cart Cart { get; set; } = null!;

    public int Quantity { get; set; }
}