using AltensorAcademy.DAL.Enums;

namespace AltensorAcademy.DAL.Entities
{
    public class Course : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string LessonDays { get; set; } = string.Empty;
        public string? Modules { get; set; }
        public string? ImagePath { get; set; }
        public CourseStatus Status { get; set; } = CourseStatus.RegistrationOpen;
        public bool IsDeleted { get; set; } = false;

        public ICollection<CourseApplication> Applications { get; set; } = new List<CourseApplication>();
    }
}
