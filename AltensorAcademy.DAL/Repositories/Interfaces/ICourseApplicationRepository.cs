using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Enums;

namespace AltensorAcademy.DAL.Repositories.Interfaces
{
    public interface ICourseApplicationRepository : IGenericRepository<CourseApplication>
    {
        Task<bool> HasActiveApplicationAsync(string userId, int courseId, CancellationToken cancellationToken = default);
        Task<List<CourseApplication>> GetAllWithCourseAsync(ApplicationStatus? statusFilter = null, int? courseIdFilter = null, CancellationToken cancellationToken = default);
        Task<List<CourseApplication>> GetByUserIdWithCourseAsync(string userId, CancellationToken cancellationToken = default);
    }
}
