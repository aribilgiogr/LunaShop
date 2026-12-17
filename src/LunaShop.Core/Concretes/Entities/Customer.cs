using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class Customer : BaseEntity
{
    public string AppUserId { get; set; } = null!;
    public virtual AppUser AppUser { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }

    public virtual ICollection<Contact> Contacts { get; set; } = [];
    public virtual ICollection<ProductReview> Reviews { get; set; } = [];
    public virtual ICollection<Cart> Carts { get; set; } = [];
    public virtual ICollection<Order> Orders { get; set; } = [];
}