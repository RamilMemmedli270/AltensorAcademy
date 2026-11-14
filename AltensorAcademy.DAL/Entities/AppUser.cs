using Microsoft.AspNetCore.Identity;

namespace AltensorAcademy.DAL.Entities
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CourseApplication> CourseApplications { get; set; } = new List<CourseApplication>();
    }
}
