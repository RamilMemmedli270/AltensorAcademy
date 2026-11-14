using AltensorAcademy.DAL.Data;
using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AltensorAcademy.DAL.Repositories.Implementations
{
    public class TeacherRepository : GenericRepository<Teacher>, ITeacherRepository
    {
        public TeacherRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Teacher>> GetActiveTeachersAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(t => !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
