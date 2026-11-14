using AltensorAcademy.DAL.Enums;

namespace AltensorAcademy.DAL.Entities
{
    public class CourseApplication : BaseEntity
    {
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public string? UserId { get; set; }
        public AppUser? User { get; set; }

        // Snapshot fields preserved even if User is deleted
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    }
}
