using AltensorAcademy.DAL.Enums;

namespace AltensorAcademy.BLL.DTOs
{
    public class CourseApplicationDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string? UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public ApplicationStatus Status { get; set; }
        public string StatusText => Status switch
        {
            ApplicationStatus.Pending => "Gözləmədədir",
            ApplicationStatus.Approved => "Təsdiqləndi / Qrupa yazıldı",
            ApplicationStatus.Cancelled => "Ləğv edildi",
            _ => "Naməlum"
        };
        public DateTime CreatedAt { get; set; }
    }
}
