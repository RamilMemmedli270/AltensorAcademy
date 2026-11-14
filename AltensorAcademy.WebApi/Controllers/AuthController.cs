using AltensorAcademy.BLL.DTOs;
using AltensorAcademy.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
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

        public AuthController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        [EnableRateLimiting("AuthPolicy")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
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
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var err = string.Join(" ", result.Errors.Select(e => e.Description));
                return BadRequest(new AuthResponseDto { Succeeded = false, Message = err });
            }

            await _userManager.AddToRoleAsync(user, "User");

            var token = GenerateJwtToken(user, "User");

            return Ok(new AuthResponseDto
            {
                Succeeded = true,
                Message = "Qeydiyyat uğurla tamamlandı!",
                Token = token,
                UserId = user.Id,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = "User"
            });
        }

        [EnableRateLimiting("AuthPolicy")]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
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
