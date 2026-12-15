using LunaShop.Core.Abstracts.Bases;

namespace LunaShop.Core.Concretes.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = null!;
    public int DisplayOrder { get; set; }

    // Üst kategori bilgisi, boşsa üst kategori yoktur.
    public string? ParentId { get; set; }
    public virtual Category? Parent { get; set; }

    // Alt kategori listesi
    public virtual ICollection<Category> SubCategories { get; set; } = [];
    public virtual ICollection<Product> Products { get; set; } = [];
}