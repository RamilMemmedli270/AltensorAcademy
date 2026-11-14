using AltensorAcademy.DAL.Entities;

namespace AltensorAcademy.DAL.Repositories.Interfaces
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<List<Course>> GetActiveCoursesAsync(CancellationToken cancellationToken = default);
        Task<Course?> GetActiveCourseByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
