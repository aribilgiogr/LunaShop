using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class Order : BaseEntity
{
    public string ConvertedCartId { get; set; } = null!;
    public string OrderNumber { get; set; } = null!;
    
    public string CustomerId { get; set; } = null!;
    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<OrderItem> Items { get; set; } = [];
}