using AltensorAcademy.BLL.DTOs;

namespace AltensorAcademy.BLL.Services.Interfaces
{
    public interface ITeacherService
    {
        Task<List<TeacherDto>> GetAllActiveTeachersAsync(CancellationToken cancellationToken = default);
        Task<(bool Succeeded, string Message)> CreateTeacherAsync(TeacherCreateDto dto, string webRootPath, CancellationToken cancellationToken = default);
        Task<(bool Succeeded, string Message)> DeleteTeacherAsync(int id, CancellationToken cancellationToken = default);
    }
}
