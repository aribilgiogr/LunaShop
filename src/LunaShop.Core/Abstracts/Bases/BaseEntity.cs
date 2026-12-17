using System.ComponentModel.DataAnnotations;

namespace LunaShop.Core.Abstracts.Bases;
public abstract class BaseEntity
{
    [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool Active { get; set; } = true;
    public bool Deleted { get; set; } = false;
}