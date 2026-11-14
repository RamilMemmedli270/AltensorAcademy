using AltensorAcademy.BLL.DTOs;
using AltensorAcademy.BLL.Services.Interfaces;
using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Enums;
using AltensorAcademy.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AltensorAcademy.BLL.Services.Implementations
{
    public class CourseApplicationService : ICourseApplicationService
    {
        private readonly ICourseApplicationRepository _applicationRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly UserManager<AppUser> _userManager;

        public CourseApplicationService(
            ICourseApplicationRepository applicationRepository,
            ICourseRepository courseRepository,
            UserManager<AppUser> userManager)
        {
            _applicationRepository = applicationRepository;
            _courseRepository = courseRepository;
            _userManager = userManager;
        }

        public async Task<(bool Succeeded, string Message)> ApplyToCourseAsync(string userId, int courseId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "İstifadəçi tapılmadı. Zəhmət olmasa yenidən daxil olun.");

            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return (false, "Admin hesabı ilə kursa müraciət edilə bilməz. Yalnız tələbə hesabları müraciət edə bilər.");

            var course = await _courseRepository.GetActiveCourseByIdAsync(courseId, cancellationToken);
            if (course == null || course.IsDeleted)
                return (false, "Müraciət etmək istədiyiniz kurs tapılmadı.");

            if (course.Status == CourseStatus.GroupFull)
                return (false, "Bu kursda qrup artıq dolub. Müraciət etmək mümkün deyil.");

            var hasActive = await _applicationRepository.HasActiveApplicationAsync(userId, courseId, cancellationToken);
            if (hasActive)
                return (false, "Siz artıq bu kursa müraciət etmisiniz (müraciətiniz gözləmədədir və ya təsdiqlənib).");

            var application = new CourseApplication
            {
                CourseId = course.Id,
                UserId = user.Id,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                Status = ApplicationStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _applicationRepository.AddAsync(application, cancellationToken);
            await _applicationRepository.SaveChangesAsync(cancellationToken);

            return (true, $"'{course.Name}' kursuna müraciətiniz uğurla qeydə alındı! Tezliklə sizinlə əlaqə saxlanılacaq.");
        }

        public async Task<List<CourseApplicationDto>> GetUserApplicationsAsync(string userId, CancellationToken cancellationToken = default)
        {
            var list = await _applicationRepository.GetByUserIdWithCourseAsync(userId, cancellationToken);
            return list.Select(MapToDto).ToList();
        }

        public async Task<List<CourseApplicationDto>> GetAllApplicationsAsync(
            ApplicationStatus? status = null,
            int? courseId = null,
            CancellationToken cancellationToken = default)
        {
            var list = await _applicationRepository.GetAllWithCourseAsync(status, courseId, cancellationToken);
            return list.Select(MapToDto).ToList();
        }

        public async Task<(bool Succeeded, string Message)> ChangeApplicationStatusAsync(int applicationId, ApplicationStatus newStatus, CancellationToken cancellationToken = default)
        {
            var app = await _applicationRepository.GetByIdAsync(applicationId, cancellationToken);
            if (app == null)
                return (false, "Müraciət tapılmadı.");

            app.Status = newStatus;
            _applicationRepository.Update(app);
            await _applicationRepository.SaveChangesAsync(cancellationToken);

            return (true, "Müraciətin statusu uğurla yeniləndi.");
        }

        public async Task<(bool Succeeded, string Message)> DeleteApplicationAsync(int applicationId, CancellationToken cancellationToken = default)
        {
            var app = await _applicationRepository.GetByIdAsync(applicationId, cancellationToken);
            if (app == null)
                return (false, "Müraciət tapılmadı.");

            _applicationRepository.Remove(app);
            await _applicationRepository.SaveChangesAsync(cancellationToken);

            return (true, "Müraciət silindi.");
        }

        private static CourseApplicationDto MapToDto(CourseApplication a) => new()
        {
            Id = a.Id,
            CourseId = a.CourseId,
            CourseName = a.Course?.Name ?? "Silinmiş Kurs",
            UserId = a.UserId,
            FullName = a.FullName,
            Email = a.Email,
            PhoneNumber = a.PhoneNumber,
            Status = a.Status,
            CreatedAt = a.CreatedAt
        };
    }
}
