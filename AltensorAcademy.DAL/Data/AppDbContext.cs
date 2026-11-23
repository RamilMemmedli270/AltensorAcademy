using AltensorAcademy.DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AltensorAcademy.DAL.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseApplication> CourseApplications { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<PageVisit> PageVisits { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<AppUser>(entity =>
            {
                entity.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.LastName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.PasswordResetCode).HasMaxLength(10);
            });

            builder.Entity<Course>(entity =>
            {
                entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Category).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Description).IsRequired().HasMaxLength(2000);
                entity.Property(c => c.LessonDays).IsRequired().HasMaxLength(150);
                entity.Property(c => c.ImagePath).HasMaxLength(500);
                entity.HasIndex(c => c.IsDeleted);
            });

            builder.Entity<CourseApplication>(entity =>
            {
                entity.Property(a => a.FullName).IsRequired().HasMaxLength(200);
                entity.Property(a => a.Email).IsRequired().HasMaxLength(256);
                entity.Property(a => a.PhoneNumber).IsRequired().HasMaxLength(50);

                entity.HasOne(a => a.Course)
                      .WithMany(c => c.Applications)
                      .HasForeignKey(a => a.CourseId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Istifadəçi silinəndə müraciət QALMALIDIR (UserId -> null)
                entity.HasOne(a => a.User)
                      .WithMany(u => u.CourseApplications)
                      .HasForeignKey(a => a.UserId)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<Teacher>(entity =>
            {
                entity.Property(t => t.FullName).IsRequired().HasMaxLength(150);
                entity.Property(t => t.Specialty).IsRequired().HasMaxLength(150);
                entity.Property(t => t.Bio).HasMaxLength(1000);
                entity.Property(t => t.ImagePath).HasMaxLength(500);
                entity.HasIndex(t => t.IsDeleted);
            });

            builder.Entity<Specialty>(entity =>
            {
                entity.Property(s => s.Name).IsRequired().HasMaxLength(150);
                entity.HasIndex(s => s.IsDeleted);
            });

            builder.Entity<PageVisit>(entity =>
            {
                entity.Property(v => v.Path).IsRequired().HasMaxLength(300);
                entity.Property(v => v.PageTitle).HasMaxLength(200);
                entity.Property(v => v.VisitorId).IsRequired().HasMaxLength(64);
                entity.Property(v => v.CourseName).HasMaxLength(200);
                entity.Property(v => v.Referrer).HasMaxLength(500);
                entity.Property(v => v.UserAgent).HasMaxLength(400);
                entity.HasIndex(v => v.CreatedAtUtc);
                entity.HasIndex(v => v.Path);
                entity.HasIndex(v => v.VisitorId);
            });
        }
    }
}
