namespace AltensorAcademy.DAL.Entities
{
    public class Teacher : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? ImagePath { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
