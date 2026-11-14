using AltensorAcademy.BLL.DTOs;
using AltensorAcademy.BLL.Services.Interfaces;
using AltensorAcademy.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AltensorAcademy.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _emailService = emailService;
        }

        [EnableRateLimiting("AuthPolicy")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = "Məlumatları düzgün daxil edin." });

            var cleanEmail = dto.Email.Trim().ToLowerInvariant();
            var existingUser = await _userManager.FindByEmailAsync(cleanEmail);
            if (existingUser != null)
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = "Bu e-poçt ünvanı ilə artıq qeydiyyat mövcuddur." });

            var cleanFirstName = SanitizeInput(dto.FirstName);
            var cleanLastName = SanitizeInput(dto.LastName);
            var cleanPhone = SanitizeInput(dto.PhoneNumber);

            if (string.IsNullOrWhiteSpace(cleanFirstName) || string.IsNullOrWhiteSpace(cleanLastName))
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = "Ad və Soyad düzgün daxil edilməlidir." });

            var user = new AppUser
            {
                FirstName = cleanFirstName,
                LastName = cleanLastName,
                Email = cleanEmail,
                UserName = cleanEmail,
                PhoneNumber = cleanPhone,
                EmailConfirmed = false,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var err = string.Join(" ", result.Errors.Select(e => e.Description));
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = err });
            }

            await _userManager.AddToRoleAsync(user, "User");
            await IssueAndSendEmailVerificationCodeAsync(user, cancellationToken);

            return Ok(new AuthResponseDto
            {
                Succeeded = true,
                RequiresEmailVerification = true,
                Message = "Qeydiyyat tamamlandı! E-poçt ünvanınıza göndərilən 6 rəqəmli təsdiq kodunu daxil edin.",
                Email = user.Email
            });
        }

        [EnableRateLimiting("AuthPolicy")]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = "E-poçt və şifrəni daxil edin." });

            var user = await _userManager.FindByEmailAsync(dto.Email.Trim());
            if (user == null)
                return Unauthorized(new AuthResponseDto { Succeeded = false, Message = "E-poçt və ya şifrə yanlışdır." });

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
            if (result.IsLockedOut)
            {
                return StatusCode(429, new AuthResponseDto
                {
                    Succeeded = false,
                    Message = "Çox sayda uğursuz giriş cəhdi edildiyi üçün hesabınız təhlükəsizlik məqsədilə 15 dəqiqəlik müvəqqəti bloklanıb."
                });
            }

            if (!result.Succeeded)
                return Unauthorized(new AuthResponseDto { Succeeded = false, Message = "E-poçt və ya şifrə yanlışdır." });

            if (!user.EmailConfirmed)
            {
                await IssueAndSendEmailVerificationCodeAsync(user, cancellationToken);
                return StatusCode(403, new AuthResponseDto
                {
                    Succeeded = false,
                    RequiresEmailVerification = true,
                    Email = user.Email,
                    Message = "E-poçt ünvanınız hələ təsdiqlənməyib. E-poçtunuza göndərilən 6 rəqəmli təsdiq kodunu daxil edin."
                });
            }

            var roles = await _userManager.GetRolesAsync(user);
            var primaryRole = roles.Contains("Admin") ? "Admin" : "User";
            var token = GenerateJwtToken(user, primaryRole);

            return Ok(new AuthResponseDto
            {
                Succeeded = true,
                Message = "Uğurla daxil oldunuz!",
                Token = token,
                UserId = user.Id,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = primaryRole
            });
        }

        [EnableRateLimiting("AuthPolicy")]
        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = "E-poçt və 6 rəqəmli kodu düzgün daxil edin." });

            var cleanEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await _userManager.FindByEmailAsync(cleanEmail);
            if (user == null)
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = "Təsdiq kodu yanlışdır və ya müddəti bitib." });

            if (user.EmailConfirmed)
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = "Bu e-poçt ünvanı artıq təsdiqlənib. Daxil ola bilərsiniz." });

            var codeBytes = Encoding.UTF8.GetBytes(dto.Code.Trim());
            var storedBytes = string.IsNullOrEmpty(user.EmailVerificationCode)
                ? Array.Empty<byte>()
                : Encoding.UTF8.GetBytes(user.EmailVerificationCode);

            if (storedBytes.Length == 0 ||
                storedBytes.Length != codeBytes.Length ||
                user.EmailVerificationCodeExpiresAt == null ||
                user.EmailVerificationCodeExpiresAt < DateTime.UtcNow ||
                !CryptographicOperations.FixedTimeEquals(storedBytes, codeBytes))
            {
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = "Təsdiq kodu yanlışdır və ya müddəti bitib." });
            }

            user.EmailConfirmed = true;
            user.EmailVerificationCode = null;
            user.EmailVerificationCodeExpiresAt = null;
            await _userManager.UpdateAsync(user);

            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            await _emailService.SendWelcomeEmailAsync(user.Email!, fullName, cancellationToken);

            var roles = await _userManager.GetRolesAsync(user);
            var primaryRole = roles.Contains("Admin") ? "Admin" : "User";
            var token = GenerateJwtToken(user, primaryRole);

            return Ok(new AuthResponseDto
            {
                Succeeded = true,
                Message = "E-poçt ünvanınız uğurla təsdiqləndi! Sistemə daxil olursunuz...",
                Token = token,
                UserId = user.Id,
                FullName = fullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = primaryRole
            });
        }

        [EnableRateLimiting("AuthPolicy")]
        [HttpPost("resend-verification")]
        public async Task<IActionResult> ResendVerification([FromBody] ResendVerificationDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { succeeded = false, message = "Düzgün e-poçt ünvanı daxil edin." });

            var cleanEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await _userManager.FindByEmailAsync(cleanEmail);
            if (user != null && !user.EmailConfirmed)
            {
                await IssueAndSendEmailVerificationCodeAsync(user, cancellationToken);
            }

            return Ok(new
            {
                succeeded = true,
                message = "Əgər bu e-poçt ünvanı təsdiqlənməyibsə, yeni 6 rəqəmli təsdiq kodu göndərildi."
            });
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Unauthorized();

            var roles = await _userManager.GetRolesAsync(user);
            var primaryRole = roles.Contains("Admin") ? "Admin" : "User";

            return Ok(new
            {
                userId = user.Id,
                fullName = $"{user.FirstName} {user.LastName}".Trim(),
                firstName = user.FirstName,
                lastName = user.LastName,
                email = user.Email,
                phoneNumber = user.PhoneNumber,
                role = primaryRole
            });
        }

        [EnableRateLimiting("AuthPolicy")]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { succeeded = false, message = "Düzgün e-poçt ünvanı daxil edin." });

            var cleanEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await _userManager.FindByEmailAsync(cleanEmail);
            if (user != null)
            {
                var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
                user.PasswordResetCode = code;
                user.PasswordResetCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);
                await _userManager.UpdateAsync(user);

                await _emailService.SendPasswordResetCodeAsync(
                    user.Email!,
                    $"{user.FirstName} {user.LastName}".Trim(),
                    code,
                    cancellationToken);
            }

            return Ok(new
            {
                succeeded = true,
                message = "Əgər bu e-poçt ünvanı sistemimizdə mövcuddursa, 6 rəqəmli təsdiq kodu göndərildi."
            });
        }

        [EnableRateLimiting("AuthPolicy")]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { succeeded = false, message = "Bütün xanaları düzgün doldurun." });

            var cleanEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await _userManager.FindByEmailAsync(cleanEmail);
            if (user == null ||
                string.IsNullOrEmpty(user.PasswordResetCode) ||
                user.PasswordResetCodeExpiresAt == null ||
                user.PasswordResetCodeExpiresAt < DateTime.UtcNow ||
                !CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(user.PasswordResetCode),
                    Encoding.UTF8.GetBytes(dto.Code.Trim())))
            {
                return BadRequest(new { succeeded = false, message = "Təsdiq kodu yanlışdır və ya müddəti bitib." });
            }

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, resetToken, dto.NewPassword);
            if (!result.Succeeded)
            {
                var err = string.Join(" ", result.Errors.Select(e => e.Description));
                return BadRequest(new { succeeded = false, message = err });
            }

            user.PasswordResetCode = null;
            user.PasswordResetCodeExpiresAt = null;
            await _userManager.UpdateAsync(user);

            return Ok(new { succeeded = true, message = "Şifrəniz uğurla yeniləndi! İndi yeni şifrə ilə daxil ola bilərsiniz." });
        }

        private async Task IssueAndSendEmailVerificationCodeAsync(AppUser user, CancellationToken cancellationToken)
        {
            var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            user.EmailVerificationCode = code;
            user.EmailVerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);
            await _userManager.UpdateAsync(user);

            await _emailService.SendEmailVerificationCodeAsync(
                user.Email!,
                $"{user.FirstName} {user.LastName}".Trim(),
                code,
                cancellationToken);
        }

        private static string SanitizeInput(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            return Regex.Replace(input, "<.*?>", string.Empty).Trim();
        }

        private string GenerateJwtToken(AppUser user, string role)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? "AltensorAcademy-2026-SuperSecretJwtSigningKey-Lenkeran-AI-MMC-XyZ987";
            var jwtIssuer = _configuration["Jwt:Issuer"] ?? "AltensorAcademy";
            var jwtAudience = _configuration["Jwt:Audience"] ?? "AltensorAcademyUsers";

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email ?? string.Empty),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
                new(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
