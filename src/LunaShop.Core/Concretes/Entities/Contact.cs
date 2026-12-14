using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class Contact : BaseEntity
{
    public string Country { get; set; } = null!;
    public string City { get; set; } = null!;
    public string District { get; set; } = null!;
    public string AddressDetail { get; set; } = null!;
    public string ContactPhone { get; set; } = null!;

    public string CustomerId { get; set; } = null!;
    public virtual Customer Customer { get; set; } = null!;
}