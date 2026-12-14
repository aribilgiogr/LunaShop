using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class Brand : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? LogoUrl { get; set; }
}

