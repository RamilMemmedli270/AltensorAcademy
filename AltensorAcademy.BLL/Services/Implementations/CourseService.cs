using AltensorAcademy.BLL.DTOs;
using AltensorAcademy.BLL.Services.Interfaces;
using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Enums;
using AltensorAcademy.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

namespace AltensorAcademy.BLL.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<List<CourseDto>> GetAllActiveCoursesAsync(CancellationToken cancellationToken = default)
        {
            var courses = await _courseRepository.GetActiveCoursesAsync(cancellationToken);
            return courses.Select(MapToDto).ToList();
        }

        public async Task<CourseDto?> GetActiveCourseByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var course = await _courseRepository.GetActiveCourseByIdAsync(id, cancellationToken);
            return course == null ? null : MapToDto(course);
        }

        public async Task<(bool Succeeded, string Message)> CreateCourseAsync(CourseCreateDto dto, string webRootPath, CancellationToken cancellationToken = default)
        {
            string? savedImagePath = null;

            if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            {
                if (!IsSafeImageUrl(dto.ImageUrl))
                    return (false, "Şəkil linki yalnız http:// və ya https:// ilə başlamalıdır.");
                savedImagePath = dto.ImageUrl.Trim();
            }

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                var (isValid, errorMsg, path) = await SaveImageAsync(dto.ImageFile, webRootPath, "courses", cancellationToken);
                if (!isValid)
                    return (false, errorMsg);

                savedImagePath = path;
            }

            var course = new Course
            {
                Name = SanitizeText(dto.Name),
                Category = SanitizeText(dto.Category),
                Description = SanitizeText(dto.Description),
                LessonDays = SanitizeText(dto.LessonDays),
                Modules = string.IsNullOrWhiteSpace(dto.Modules) ? null : SanitizeText(dto.Modules),
                ImagePath = savedImagePath,
                Status = dto.Status,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _courseRepository.AddAsync(course, cancellationToken);
            await _courseRepository.SaveChangesAsync(cancellationToken);

            return (true, "Kurs uğurla əlavə edildi.");
        }

        public async Task<(bool Succeeded, string Message)> UpdateCourseAsync(CourseUpdateDto dto, string webRootPath, CancellationToken cancellationToken = default)
        {
            var course = await _courseRepository.GetActiveCourseByIdAsync(dto.Id, cancellationToken);
            if (course == null)
                return (false, "Kurs tapılmadı.");

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                var (isValid, errorMsg, newPath) = await SaveImageAsync(dto.ImageFile, webRootPath, "courses", cancellationToken);
                if (!isValid)
                    return (false, errorMsg);

                DeleteOldImage(course.ImagePath, webRootPath);
                course.ImagePath = newPath;
            }
            else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            {
                if (!IsSafeImageUrl(dto.ImageUrl))
                    return (false, "Şəkil linki yalnız http:// və ya https:// ilə başlamalıdır.");
                course.ImagePath = dto.ImageUrl.Trim();
            }

            course.Name = SanitizeText(dto.Name);
            course.Category = SanitizeText(dto.Category);
            course.Description = SanitizeText(dto.Description);
            course.LessonDays = SanitizeText(dto.LessonDays);
            course.Modules = string.IsNullOrWhiteSpace(dto.Modules) ? null : SanitizeText(dto.Modules);
            course.Status = dto.Status;

            _courseRepository.Update(course);
            await _courseRepository.SaveChangesAsync(cancellationToken);

            return (true, "Kurs məlumatları uğurla yeniləndi.");
        }

        public async Task<(bool Succeeded, string Message)> SoftDeleteCourseAsync(int id, CancellationToken cancellationToken = default)
        {
            var course = await _courseRepository.GetActiveCourseByIdAsync(id, cancellationToken);
            if (course == null)
                return (false, "Kurs tapılmadı.");

            course.IsDeleted = true;
            _courseRepository.Update(course);
            await _courseRepository.SaveChangesAsync(cancellationToken);

            return (true, "Kurs uğurla silindi.");
        }

        public async Task<(bool Succeeded, string Message)> ToggleCourseStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            var course = await _courseRepository.GetActiveCourseByIdAsync(id, cancellationToken);
            if (course == null)
                return (false, "Kurs tapılmadı.");

            course.Status = course.Status == CourseStatus.RegistrationOpen
                ? CourseStatus.GroupFull
                : CourseStatus.RegistrationOpen;

            _courseRepository.Update(course);
            await _courseRepository.SaveChangesAsync(cancellationToken);

            var statusLabel = course.Status == CourseStatus.RegistrationOpen ? "Qeydiyyat Açıqdır" : "Qrup Dolub";
            return (true, $"Kursun statusu '{statusLabel}' olaraq dəyişdirildi.");
        }

        private static CourseDto MapToDto(Course c) => new()
        {
            Id = c.Id,
            Name = c.Name,
            Category = c.Category,
            Description = c.Description,
            LessonDays = c.LessonDays,
            Modules = c.Modules,
            ImagePath = c.ImagePath,
            Status = c.Status,
            CreatedAt = c.CreatedAt
        };

        internal static string SanitizeText(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            // Strip HTML/script tags to prevent Stored XSS
            var stripped = Regex.Replace(input, "<.*?>", string.Empty);
            return stripped.Trim();
        }

        internal static bool IsSafeImageUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return true;
            var trimmed = url.Trim();
            if (trimmed.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase)) return true;
            return Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        internal static async Task<(bool IsValid, string ErrorMessage, string? RelativePath)> SaveImageAsync(
            IFormFile file, string webRootPath, string folderName, CancellationToken cancellationToken)
        {
            if (file.Length <= 0 || file.Length > MaxFileSize)
                return (false, "Şəklin həcmi maksimum 5 MB ola bilər.", null);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return (false, "Yalnız .jpg, .jpeg, .png və .webp formatlı şəkillər qəbul edilir.", null);

            // Validate Magic Bytes (File Signature) to block fake .jpg/.png executable uploads
            await using var readStream = file.OpenReadStream();
            var headerBytes = new byte[12];
            var bytesRead = await readStream.ReadAsync(headerBytes.AsMemory(0, 12), cancellationToken);
            if (!IsValidImageSignature(headerBytes, bytesRead))
                return (false, "Yüklənən fayl həqiqi şəkil faylı deyil (təhlükəsizlik yoxlamasından keçmədi).", null);

            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            var uploadsFolder = Path.Combine(webRootPath, "uploads", folderName);
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

            readStream.Position = 0;
            await using var fileStream = new FileStream(fullPath, FileMode.Create);
            await readStream.CopyToAsync(fileStream, cancellationToken);

            return (true, string.Empty, $"/uploads/{folderName}/{uniqueFileName}");
        }

        private static bool IsValidImageSignature(byte[] header, int length)
        {
            if (length < 4) return false;

            // JPEG: FF D8 FF
            if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                return true;

            // PNG: 89 50 4E 47
            if (header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47)
                return true;

            // WEBP: "RIFF" .... "WEBP"
            if (length >= 12 &&
                header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)
                return true;

            return false;
        }

        internal static void DeleteOldImage(string? relativePath, string webRootPath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/uploads/")) return;

            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            var fileNameOnly = Path.GetFileName(relativePath);
            if (string.IsNullOrWhiteSpace(fileNameOnly)) return;

            var fullPath = Path.Combine(webRootPath, "uploads", "courses", fileNameOnly);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
