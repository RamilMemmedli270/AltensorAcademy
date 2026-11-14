using AltensorAcademy.BLL.DTOs;

namespace AltensorAcademy.BLL.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetAllActiveCoursesAsync(CancellationToken cancellationToken = default);
        Task<CourseDto?> GetActiveCourseByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<(bool Succeeded, string Message)> CreateCourseAsync(CourseCreateDto dto, string webRootPath, CancellationToken cancellationToken = default);
        Task<(bool Succeeded, string Message)> UpdateCourseAsync(CourseUpdateDto dto, string webRootPath, CancellationToken cancellationToken = default);
        Task<(bool Succeeded, string Message)> SoftDeleteCourseAsync(int id, CancellationToken cancellationToken = default);
        Task<(bool Succeeded, string Message)> ToggleCourseStatusAsync(int id, CancellationToken cancellationToken = default);
    }
}
