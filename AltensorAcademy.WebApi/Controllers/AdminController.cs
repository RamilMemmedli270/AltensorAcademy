using AltensorAcademy.BLL.DTOs;
using AltensorAcademy.BLL.Services.Interfaces;
using AltensorAcademy.DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        private readonly IWebHostEnvironment _env;

        public AdminController(
            IAdminService adminService,
            ICourseApplicationService applicationService,
            ICourseService courseService,
            ITeacherService teacherService,
            IWebHostEnvironment env)
        {
            _adminService = adminService;
            _applicationService = applicationService;
            _courseService = courseService;
            _teacherService = teacherService;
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
    }
}
