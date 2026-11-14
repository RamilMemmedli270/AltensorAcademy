using AltensorAcademy.DAL.Data;
using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AltensorAcademy.DAL.Repositories.Implementations
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Course>> GetActiveCoursesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<Course?> GetActiveCourseByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);
        }
    }
}
