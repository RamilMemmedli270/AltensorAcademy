using System.ComponentModel.DataAnnotations;

namespace AltensorAcademy.BLL.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Ad tələb olunur.")]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad tələb olunur.")]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-poçt tələb olunur.")]
        [EmailAddress(ErrorMessage = "Düzgün e-poçt ünvanı daxil edin.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon nömrəsi məcburidir.")]
        [Phone(ErrorMessage = "Düzgün telefon nömrəsi daxil edin.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifrə tələb olunur.")]
        [MinLength(6, ErrorMessage = "Şifrə ən azı 6 simvoldan ibarət olmalıdır.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifrə təkrarı tələb olunur.")]
        [Compare(nameof(Password), ErrorMessage = "Şifrələr uyğun gəlmir.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        [Required(ErrorMessage = "E-poçt tələb olunur.")]
        [EmailAddress(ErrorMessage = "Düzgün e-poçt ünvanı daxil edin.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifrə tələb olunur.")]
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponseDto
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Role { get; set; }
    }
}
