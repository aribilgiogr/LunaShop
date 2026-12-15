using System.ComponentModel.DataAnnotations;

namespace LunaShop.Core.Concretes.DTOs.Auth;

public class RegisterDto
{
    [Required(ErrorMessage = "İsim alanı zorunludur!")]
    [Display(Name = "İsminiz:", Prompt = "İsminiz")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Soyisim alanı zorunludur!")]
    [Display(Name = "Soyisminiz:", Prompt = "Soyisminiz")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "E-posta adresi zorunludur!")]
    [Display(Name = "E-posta Adresiniz", Prompt = "isim.soyisim@ornek.com")]
    [EmailAddress(ErrorMessage = "E-posta adresinizin formatı yanlış!")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Parola zorunludur!")]
    [Display(Name = "Parolanız", Prompt = "Parolanız")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Parola onayı zorunludur!")]
    [Display(Name = "Onay Parolanız", Prompt = "Onay Parolanız")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = null!;
}