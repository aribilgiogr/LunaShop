using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class OrderItem : BaseEntity
{
    public string OrderId { get; set; } = null!;
    public virtual Order Order { get; set; } = null!;

    public string ProductId { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}