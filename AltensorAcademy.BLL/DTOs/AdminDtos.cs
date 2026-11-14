namespace AltensorAcademy.BLL.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalApplicationsCount { get; set; }
        public int PendingApplicationsCount { get; set; }
        public int RegisteredUsersCount { get; set; }
        public int ActiveCoursesCount { get; set; }
    }

    public class UserListItemDto
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
