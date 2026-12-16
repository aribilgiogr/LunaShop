namespace LunaShop.Core.Concretes.DTOs.Auth;

public class ProfileDto
{
    public string Id { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
    public Dictionary<string, object?> MetaData { get; set; } = [];
}