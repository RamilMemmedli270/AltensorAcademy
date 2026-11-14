using AltensorAcademy.BLL.DTOs;

namespace AltensorAcademy.BLL.Services.Interfaces
{
    public interface IAdminService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken cancellationToken = default);
        Task<List<UserListItemDto>> GetRegisteredUsersAsync(CancellationToken cancellationToken = default);
        Task<(bool Succeeded, string Message)> DeleteUserAsync(string userId, CancellationToken cancellationToken = default);
    }
}
