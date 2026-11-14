using AltensorAcademy.BLL.DTOs;
using AltensorAcademy.BLL.Services.Interfaces;
using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Repositories.Interfaces;

namespace AltensorAcademy.BLL.Services.Implementations
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;

        public TeacherService(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public async Task<List<TeacherDto>> GetAllActiveTeachersAsync(CancellationToken cancellationToken = default)
        {
            var teachers = await _teacherRepository.GetActiveTeachersAsync(cancellationToken);
            return teachers.Select(t => new TeacherDto
            {
                Id = t.Id,
                FullName = t.FullName,
                Specialty = t.Specialty,
                Bio = t.Bio,
                ImagePath = t.ImagePath,
                CreatedAt = t.CreatedAt
            }).ToList();
        }

        public async Task<(bool Succeeded, string Message)> CreateTeacherAsync(TeacherCreateDto dto, string webRootPath, CancellationToken cancellationToken = default)
        {
            string? savedImagePath = null;

            if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            {
                if (!CourseService.IsSafeImageUrl(dto.ImageUrl))
                    return (false, "Şəkil linki yalnız http:// və ya https:// ilə başlamalıdır.");
                savedImagePath = dto.ImageUrl.Trim();
            }

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                var (isValid, errorMsg, path) = await CourseService.SaveImageAsync(dto.ImageFile, webRootPath, "teachers", cancellationToken);
                if (!isValid)
                    return (false, errorMsg);

                savedImagePath = path;
            }

            var teacher = new Teacher
            {
                FullName = CourseService.SanitizeText(dto.FullName),
                Specialty = CourseService.SanitizeText(dto.Specialty),
                Bio = CourseService.SanitizeText(dto.Bio),
                ImagePath = savedImagePath,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _teacherRepository.AddAsync(teacher, cancellationToken);
            await _teacherRepository.SaveChangesAsync(cancellationToken);

            return (true, "Müəllim uğurla əlavə edildi.");
        }

        public async Task<(bool Succeeded, string Message)> DeleteTeacherAsync(int id, CancellationToken cancellationToken = default)
        {
            var teacher = await _teacherRepository.GetByIdAsync(id, cancellationToken);
            if (teacher == null || teacher.IsDeleted)
                return (false, "Müəllim tapılmadı.");

            teacher.IsDeleted = true;
            _teacherRepository.Update(teacher);
            await _teacherRepository.SaveChangesAsync(cancellationToken);

            return (true, "Müəllim siyahıdan silindi.");
        }
    }
}
