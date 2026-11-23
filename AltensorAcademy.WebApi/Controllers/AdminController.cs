using AltensorAcademy.BLL.DTOs;
using AltensorAcademy.BLL.Services.Interfaces;
using AltensorAcademy.DAL.Data;
using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace AltensorAcademy.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ICourseApplicationService _applicationService;
        private readonly ICourseService _courseService;
        private readonly ITeacherService _teacherService;
        private readonly AppDbContext _dbContext;
        private readonly IWebHostEnvironment _env;

        public AdminController(
            IAdminService adminService,
            ICourseApplicationService applicationService,
            ICourseService courseService,
            ITeacherService teacherService,
            AppDbContext dbContext,
            IWebHostEnvironment env)
        {
            _adminService = adminService;
            _applicationService = applicationService;
            _courseService = courseService;
            _teacherService = teacherService;
            _dbContext = dbContext;
            _env = env;
        }

        // 1. Dashboard (4 Real Rəqəm)
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats(CancellationToken cancellationToken)
        {
            var stats = await _adminService.GetDashboardStatsAsync(cancellationToken);
            return Ok(stats);
        }

        // 2. Dərslərə Gələn Müraciətləri İdarə Etmək
        [HttpGet("applications")]
        public async Task<IActionResult> GetApplications([FromQuery] ApplicationStatus? status, [FromQuery] int? courseId, CancellationToken cancellationToken)
        {
            var list = await _applicationService.GetAllApplicationsAsync(status, courseId, cancellationToken);
            return Ok(list);
        }

        [HttpPut("applications/{id:int}/status")]
        public async Task<IActionResult> UpdateApplicationStatus(int id, [FromQuery] ApplicationStatus newStatus, CancellationToken cancellationToken)
        {
            var (succeeded, message) = await _applicationService.ChangeApplicationStatusAsync(id, newStatus, cancellationToken);
            if (!succeeded) return BadRequest(new { succeeded = false, message });
            return Ok(new { succeeded = true, message });
        }

        [HttpDelete("applications/{id:int}")]
        public async Task<IActionResult> DeleteApplication(int id, CancellationToken cancellationToken)
        {
            var (succeeded, message) = await _applicationService.DeleteApplicationAsync(id, cancellationToken);
            if (!succeeded) return BadRequest(new { succeeded = false, message });
            return Ok(new { succeeded = true, message });
        }

        // 3. Kursları İdarə Etmək (Əlavə et / Dəyiş / Sil / Status Dəyiş)
        [HttpGet("courses")]
        public async Task<IActionResult> GetCourses(CancellationToken cancellationToken)
        {
            var courses = await _courseService.GetAllActiveCoursesAsync(cancellationToken);
            return Ok(courses);
        }

        [HttpPost("courses")]
        public async Task<IActionResult> CreateCourse([FromForm] CourseCreateDto dto, CancellationToken cancellationToken)
        {
            var (succeeded, message) = await _courseService.CreateCourseAsync(dto, _env.WebRootPath, cancellationToken);
            if (!succeeded) return BadRequest(new { succeeded = false, message });
            return Ok(new { succeeded = true, message });
        }

        [HttpPut("courses/{id:int}")]
        public async Task<IActionResult> UpdateCourse(int id, [FromForm] CourseUpdateDto dto, CancellationToken cancellationToken)
        {
            dto.Id = id;
            var (succeeded, message) = await _courseService.UpdateCourseAsync(dto, _env.WebRootPath, cancellationToken);
            if (!succeeded) return BadRequest(new { succeeded = false, message });
            return Ok(new { succeeded = true, message });
        }

        [HttpPatch("courses/{id:int}/toggle-status")]
        public async Task<IActionResult> ToggleCourseStatus(int id, CancellationToken cancellationToken)
        {
            var (succeeded, message) = await _courseService.ToggleCourseStatusAsync(id, cancellationToken);
            if (!succeeded) return BadRequest(new { succeeded = false, message });
            return Ok(new { succeeded = true, message });
        }

        [HttpDelete("courses/{id:int}")]
        public async Task<IActionResult> DeleteCourse(int id, CancellationToken cancellationToken)
        {
            var (succeeded, message) = await _courseService.SoftDeleteCourseAsync(id, cancellationToken);
            if (!succeeded) return BadRequest(new { succeeded = false, message });
            return Ok(new { succeeded = true, message });
        }

        // 4. Müəllimləri İdarə Etmək (Əlavə et / Sil)
        [HttpGet("teachers")]
        public async Task<IActionResult> GetTeachers(CancellationToken cancellationToken)
        {
            var teachers = await _teacherService.GetAllActiveTeachersAsync(cancellationToken);
            return Ok(teachers);
        }

        [HttpPost("teachers")]
        public async Task<IActionResult> CreateTeacher([FromForm] TeacherCreateDto dto, CancellationToken cancellationToken)
        {
            var (succeeded, message) = await _teacherService.CreateTeacherAsync(dto, _env.WebRootPath, cancellationToken);
            if (!succeeded) return BadRequest(new { succeeded = false, message });
            return Ok(new { succeeded = true, message });
        }

        [HttpDelete("teachers/{id:int}")]
        public async Task<IActionResult> DeleteTeacher(int id, CancellationToken cancellationToken)
        {
            var (succeeded, message) = await _teacherService.DeleteTeacherAsync(id, cancellationToken);
            if (!succeeded) return BadRequest(new { succeeded = false, message });
            return Ok(new { succeeded = true, message });
        }

        // 5. Qeydiyyatdan Keçən İstifadəçiləri Görmək və Silmək
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
        {
            var users = await _adminService.GetRegisteredUsersAsync(cancellationToken);
            return Ok(users);
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(string id, CancellationToken cancellationToken)
        {
            var (succeeded, message) = await _adminService.DeleteUserAsync(id, cancellationToken);
            if (!succeeded) return BadRequest(new { succeeded = false, message });
            return Ok(new { succeeded = true, message });
        }

        // 6. İxtisas Sahələrini (Parametrik) İdarə Etmək
        [HttpGet("specialties")]
        public async Task<IActionResult> GetSpecialties(CancellationToken cancellationToken)
        {
            var list = await _dbContext.Specialties
                .Where(s => !s.IsDeleted)
                .OrderBy(s => s.Name)
                .Select(s => new { s.Id, s.Name, s.CreatedAt })
                .ToListAsync(cancellationToken);

            return Ok(list);
        }

        [HttpPost("specialties")]
        public async Task<IActionResult> CreateSpecialty([FromBody] SpecialtyCreateRequest dto, CancellationToken cancellationToken)
        {
            var cleanName = Regex.Replace(dto?.Name ?? string.Empty, "<.*?>", string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(cleanName) || cleanName.Length > 150)
                return BadRequest(new { succeeded = false, message = "İxtisas sahəsinin adını düzgün daxil edin (maks. 150 simvol)." });

            var normalized = cleanName.ToLowerInvariant();
            var existing = await _dbContext.Specialties
                .FirstOrDefaultAsync(s => s.Name.ToLower() == normalized, cancellationToken);

            if (existing != null)
            {
                if (!existing.IsDeleted)
                    return BadRequest(new { succeeded = false, message = "Bu ixtisas sahəsi artıq mövcuddur." });

                existing.IsDeleted = false;
                existing.Name = cleanName;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return Ok(new { succeeded = true, message = "İxtisas sahəsi bərpa edildi.", specialty = new { existing.Id, existing.Name, existing.CreatedAt } });
            }

            var specialty = new Specialty
            {
                Name = cleanName,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.Specialties.AddAsync(specialty, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new { succeeded = true, message = "İxtisas sahəsi əlavə edildi.", specialty = new { specialty.Id, specialty.Name, specialty.CreatedAt } });
        }

        [HttpDelete("specialties/{id:int}")]
        public async Task<IActionResult> DeleteSpecialty(int id, CancellationToken cancellationToken)
        {
            var specialty = await _dbContext.Specialties.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);
            if (specialty == null)
                return NotFound(new { succeeded = false, message = "İxtisas sahəsi tapılmadı." });

            specialty.IsDeleted = true;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new { succeeded = true, message = "İxtisas sahəsi silindi." });
        }

        public class SpecialtyCreateRequest
        {
            public string Name { get; set; } = string.Empty;
        }

        // 6. Sayt Trafiki və Statistika
        [HttpGet("traffic")]
        public async Task<IActionResult> GetTrafficStats(CancellationToken cancellationToken)
        {
            // Baku time = UTC+4
            var bakuOffset = TimeSpan.FromHours(4);
            var nowUtc = DateTime.UtcNow;
            var nowBaku = nowUtc + bakuOffset;
            var todayStartUtc = nowBaku.Date - bakuOffset;
            var weekStartUtc = nowBaku.Date.AddDays(-6) - bakuOffset;
            var monthStartUtc = nowBaku.Date.AddDays(-29) - bakuOffset;
            var seriesStartUtc = nowBaku.Date.AddDays(-13) - bakuOffset;

            var allVisits = await _dbContext.PageVisits
                .AsNoTracking()
                .Where(v => v.CreatedAtUtc >= monthStartUtc)
                .Select(v => new
                {
                    v.Path,
                    v.PageTitle,
                    v.VisitorId,
                    v.CourseId,
                    v.CourseName,
                    v.Referrer,
                    v.CreatedAtUtc
                })
                .ToListAsync(cancellationToken);

            var totalViews = await _dbContext.PageVisits.CountAsync(cancellationToken);
            var totalVisitors = await _dbContext.PageVisits
                .Select(v => v.VisitorId)
                .Distinct()
                .CountAsync(cancellationToken);

            var todayList = allVisits.Where(v => v.CreatedAtUtc >= todayStartUtc).ToList();
            var weekList = allVisits.Where(v => v.CreatedAtUtc >= weekStartUtc).ToList();

            var topPages = allVisits
                .GroupBy(v => v.Path)
                .Select(g => new
                {
                    path = g.Key,
                    pageTitle = g.Select(x => x.PageTitle).FirstOrDefault(t => !string.IsNullOrWhiteSpace(t)) ?? g.Key,
                    views = g.Count(),
                    uniqueVisitors = g.Select(x => x.VisitorId).Distinct().Count()
                })
                .OrderByDescending(x => x.views)
                .Take(10)
                .ToList();

            var courseIds = allVisits
                .Where(v => v.CourseId.HasValue)
                .Select(v => v.CourseId!.Value)
                .Distinct()
                .ToList();

            var courseNameMap = courseIds.Count > 0
                ? await _dbContext.Courses
                    .AsNoTracking()
                    .Where(c => courseIds.Contains(c.Id))
                    .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken)
                : new Dictionary<int, string>();

            var topCourses = allVisits
                .Where(v => v.CourseId.HasValue || !string.IsNullOrWhiteSpace(v.CourseName))
                .GroupBy(v => new
                {
                    v.CourseId,
                    Name = !string.IsNullOrWhiteSpace(v.CourseName)
                        ? v.CourseName!
                        : (v.CourseId.HasValue && courseNameMap.TryGetValue(v.CourseId.Value, out var cn) ? cn : $"Kurs #{v.CourseId}")
                })
                .Select(g => new
                {
                    courseId = g.Key.CourseId,
                    courseName = g.Key.Name,
                    views = g.Count(),
                    uniqueVisitors = g.Select(x => x.VisitorId).Distinct().Count()
                })
                .OrderByDescending(x => x.views)
                .Take(10)
                .ToList();

            var dailyLookup = allVisits
                .Where(v => v.CreatedAtUtc >= seriesStartUtc)
                .GroupBy(v => (v.CreatedAtUtc + bakuOffset).Date)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        views = g.Count(),
                        visitors = g.Select(x => x.VisitorId).Distinct().Count()
                    });

            var dailySeries = Enumerable.Range(0, 14)
                .Select(i => nowBaku.Date.AddDays(-13 + i))
                .Select(day => new
                {
                    date = day.ToString("dd.MM"),
                    views = dailyLookup.TryGetValue(day, out var d) ? d.views : 0,
                    visitors = dailyLookup.TryGetValue(day, out var d2) ? d2.visitors : 0
                })
                .ToList();

            var recentVisits = allVisits
                .OrderByDescending(v => v.CreatedAtUtc)
                .Take(20)
                .Select(v => new
                {
                    path = v.Path,
                    pageTitle = v.PageTitle ?? v.Path,
                    courseName = v.CourseName,
                    referrer = v.Referrer,
                    timeBaku = (v.CreatedAtUtc + bakuOffset).ToString("dd.MM.yyyy HH:mm")
                })
                .ToList();

            return Ok(new
            {
                todayViews = todayList.Count,
                todayVisitors = todayList.Select(v => v.VisitorId).Distinct().Count(),
                weekViews = weekList.Count,
                weekVisitors = weekList.Select(v => v.VisitorId).Distinct().Count(),
                monthViews = allVisits.Count,
                monthVisitors = allVisits.Select(v => v.VisitorId).Distinct().Count(),
                totalViews,
                totalVisitors,
                topPages,
                topCourses,
                dailySeries,
                recentVisits
            });
        }
    }
}
