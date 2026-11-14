using AltensorAcademy.DAL.Entities;

namespace AltensorAcademy.DAL.Repositories.Interfaces
{
    public interface ITeacherRepository : IGenericRepository<Teacher>
    {
        Task<List<Teacher>> GetActiveTeachersAsync(CancellationToken cancellationToken = default);
    }
}
