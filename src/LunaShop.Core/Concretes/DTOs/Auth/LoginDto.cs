using System.ComponentModel.DataAnnotations;

namespace LunaShop.Core.Concretes.DTOs.Auth;

public class LoginDto
{
    [Required(ErrorMessage = "E-posta adresi zorunludur!")]
    [Display(Name="E-posta Adresiniz",Prompt = "isim.soyisim@ornek.com")]
    [EmailAddress(ErrorMessage = "E-posta adresinizin formatı yanlış!")]
    public string Email { get; set; } = null!;
    
    [Required(ErrorMessage = "Parola zorunludur!")]
    [Display(Name = "Parolanız", Prompt = "Parolanız")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Beni Hatırla")]
    public bool RememberMe { get; set; }
}