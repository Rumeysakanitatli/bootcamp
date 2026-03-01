using System.ComponentModel.DataAnnotations;

namespace Basic.Models
{
    public class Loginvm
    {
        [Required(ErrorMessage = "Ad soyad zorunludur")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Email zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir email girin")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Şifre zorunludur")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Şifre onayı zorunludur")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor")]
        public string ConfirmPassword { get; set; } = "";
    }
}