using AltensorAcademy.BLL.DTOs;
using AltensorAcademy.BLL.Services.Interfaces;
using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Enums;
using AltensorAcademy.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AltensorAcademy.BLL.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly ICourseApplicationRepository _applicationRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly UserManager<AppUser> _userManager;

        public AdminService(
            ICourseApplicationRepository applicationRepository,
            ICourseRepository courseRepository,
            UserManager<AppUser> userManager)
        {
            _applicationRepository = applicationRepository;
            _courseRepository = courseRepository;
            _userManager = userManager;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken cancellationToken = default)
        {
            var totalApplications = await _applicationRepository.CountAsync(null, cancellationToken);
            var pendingApplications = await _applicationRepository.CountAsync(a => a.Status == ApplicationStatus.Pending, cancellationToken);
            var activeCourses = await _courseRepository.CountAsync(c => !c.IsDeleted && c.Status == CourseStatus.RegistrationOpen, cancellationToken);

            var usersInUserRole = await _userManager.GetUsersInRoleAsync("User");

            return new DashboardStatsDto
            {
                TotalApplicationsCount = totalApplications,
                PendingApplicationsCount = pendingApplications,
                RegisteredUsersCount = usersInUserRole.Count,
                ActiveCoursesCount = activeCourses
            };
        }

        public async Task<List<UserListItemDto>> GetRegisteredUsersAsync(CancellationToken cancellationToken = default)
        {
            var usersInUserRole = await _userManager.GetUsersInRoleAsync("User");

            return usersInUserRole
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new UserListItemDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email ?? string.Empty,
                    PhoneNumber = u.PhoneNumber,
                    CreatedAt = u.CreatedAt
                })
                .ToList();
        }

        public async Task<(bool Succeeded, string Message)> DeleteUserAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "İstifadəçi tapılmadı.");

            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return (false, "Admin hesabı silinə bilməz!");

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return (false, "İstifadəçi silinərkən xəta baş verdi.");

            return (true, "İstifadəçi uğurla silindi (onun müraciətləri sistemdə saxlanıldı).");
        }
    }
}
