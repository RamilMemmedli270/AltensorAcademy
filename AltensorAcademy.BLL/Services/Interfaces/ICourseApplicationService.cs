using AltensorAcademy.BLL.DTOs;
using AltensorAcademy.DAL.Enums;

namespace AltensorAcademy.BLL.Services.Interfaces
{
    public interface ICourseApplicationService
    {
        Task<(bool Succeeded, string Message)> ApplyToCourseAsync(string userId, int courseId, CancellationToken cancellationToken = default);
        Task<List<CourseApplicationDto>> GetUserApplicationsAsync(string userId, CancellationToken cancellationToken = default);
        Task<List<CourseApplicationDto>> GetAllApplicationsAsync(ApplicationStatus? status = null, int? courseId = null, CancellationToken cancellationToken = default);
        Task<(bool Succeeded, string Message)> ChangeApplicationStatusAsync(int applicationId, ApplicationStatus newStatus, CancellationToken cancellationToken = default);
        Task<(bool Succeeded, string Message)> DeleteApplicationAsync(int applicationId, CancellationToken cancellationToken = default);
    }
}
