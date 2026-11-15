namespace AltensorAcademy.DAL.Entities
{
    public class Specialty : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
    }
}
