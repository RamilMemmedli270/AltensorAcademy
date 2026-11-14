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
        public bool RequiresEmailVerification { get; set; }
        public string? Token { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Role { get; set; }
    }

    public class VerifyEmailDto
    {
        [Required(ErrorMessage = "E-poçt tələb olunur.")]
        [EmailAddress(ErrorMessage = "Düzgün e-poçt ünvanı daxil edin.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Təsdiq kodu tələb olunur.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Təsdiq kodu 6 rəqəmdən ibarət olmalıdır.")]
        public string Code { get; set; } = string.Empty;
    }

    public class ResendVerificationDto
    {
        [Required(ErrorMessage = "E-poçt tələb olunur.")]
        [EmailAddress(ErrorMessage = "Düzgün e-poçt ünvanı daxil edin.")]
        public string Email { get; set; } = string.Empty;
    }

    public class ForgotPasswordDto
    {
        [Required(ErrorMessage = "E-poçt tələb olunur.")]
        [EmailAddress(ErrorMessage = "Düzgün e-poçt ünvanı daxil edin.")]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordDto
    {
        [Required(ErrorMessage = "E-poçt tələb olunur.")]
        [EmailAddress(ErrorMessage = "Düzgün e-poçt ünvanı daxil edin.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Təsdiq kodu tələb olunur.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Təsdiq kodu 6 rəqəmdən ibarət olmalıdır.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifrə tələb olunur.")]
        [MinLength(6, ErrorMessage = "Şifrə ən azı 6 simvoldan ibarət olmalıdır.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifrə təkrarı tələb olunur.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifrələr uyğun gəlmir.")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
