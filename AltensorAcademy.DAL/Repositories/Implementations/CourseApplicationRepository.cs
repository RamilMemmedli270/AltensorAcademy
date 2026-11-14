using AltensorAcademy.DAL.Data;
using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Enums;
using AltensorAcademy.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AltensorAcademy.DAL.Repositories.Implementations
{
    public class CourseApplicationRepository : GenericRepository<CourseApplication>, ICourseApplicationRepository
    {
        public CourseApplicationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> HasActiveApplicationAsync(string userId, int courseId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(a =>
                a.UserId == userId &&
                a.CourseId == courseId &&
                (a.Status == ApplicationStatus.Pending || a.Status == ApplicationStatus.Approved),
                cancellationToken);
        }

        public async Task<List<CourseApplication>> GetAllWithCourseAsync(
            ApplicationStatus? statusFilter = null,
            int? courseIdFilter = null,
            CancellationToken cancellationToken = default)
        {
            var query = _dbSet
                .AsNoTracking()
                .Include(a => a.Course)
                .AsQueryable();

            if (statusFilter.HasValue)
            {
                query = query.Where(a => a.Status == statusFilter.Value);
            }

            if (courseIdFilter.HasValue)
            {
                query = query.Where(a => a.CourseId == courseIdFilter.Value);
            }

            return await query
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<CourseApplication>> GetByUserIdWithCourseAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(a => a.Course)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
