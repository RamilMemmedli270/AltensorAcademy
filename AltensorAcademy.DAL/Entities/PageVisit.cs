namespace AltensorAcademy.DAL.Entities
{
    public class PageVisit : BaseEntity
    {
        public string Path { get; set; } = string.Empty;
        public string? PageTitle { get; set; }
        public string VisitorId { get; set; } = string.Empty;
        public int? CourseId { get; set; }
        public string? CourseName { get; set; }
        public string? Referrer { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
