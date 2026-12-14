using LunaShop.Core.Concretes.Enums;
using Microsoft.AspNetCore.Identity;

namespace LunaShop.Core.Concretes.Entities;

public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool Deleted { get; set; } = false;
    public bool Active { get; set; } = true;
    public UserType Role { get; set; }

    public virtual Customer? CustomerProfile { get; set; }
}