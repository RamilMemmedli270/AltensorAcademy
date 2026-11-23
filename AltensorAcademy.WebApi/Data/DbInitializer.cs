using AltensorAcademy.DAL.Data;
using AltensorAcademy.DAL.Entities;
using AltensorAcademy.DAL.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AltensorAcademy.WebApi.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            await context.Database.MigrateAsync();

            // 1. Seed Roles ("Admin", "User")
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Default Admin User from appsettings.Development.json
            var adminEmail = configuration["AdminSeed:Email"] ?? "admin@altensor.com";
            var adminPassword = configuration["AdminSeed:Password"] ?? "Admin123!";
            var adminFirstName = configuration["AdminSeed:FirstName"] ?? "Admin";
            var adminLastName = configuration["AdminSeed:LastName"] ?? "";
            var adminPhone = configuration["AdminSeed:PhoneNumber"] ?? "+994104727578";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = adminFirstName,
                    LastName = adminLastName,
                    PhoneNumber = adminPhone,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            else
            {
                if (adminUser.FirstName != adminFirstName || adminUser.LastName != adminLastName)
                {
                    adminUser.FirstName = adminFirstName;
                    adminUser.LastName = adminLastName;
                    await userManager.UpdateAsync(adminUser);
                }

                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Seed 6 Official Altensor Academy Brochure Courses if none exist
            if (!await context.Courses.AnyAsync())
            {
                var sampleCourses = new List<Course>
                {
                    new()
                    {
                        Name = "Full-stack Proqramlaşdırma (AI ilə)",
                        Category = "Proqramlaşdırma",
                        Description = "Həm istifadəçi interfeysi (Frontend), həm də server məntiqi (Backend) üzrə tam funksional veb tətbiqlərin süni intellekt alətləri ilə hazırlanması.",
                        LessonDays = "B.ertəsi - Cümə / Şənbə",
                        ImagePath = "https://images.unsplash.com/photo-1555066931-4365d14bab8c?auto=format&fit=crop&w=600&q=80",
                        Status = CourseStatus.RegistrationOpen,
                        CreatedAt = DateTime.UtcNow
                    },
                    new()
                    {
                        Name = "Mobil Proqramlaşdırma",
                        Category = "Mobil İnkşaf",
                        Description = "iOS və Android platformaları üçün müasir, sürətli və istifadəçi dostu mobil tətbiqlərin sıfırdan hazırlanması və tətbiq mağazalarında yayımlanması.",
                        LessonDays = "B.ertəsi - Cümə / Şənbə",
                        ImagePath = "https://images.unsplash.com/photo-1512941937669-90a1b58e7e9c?auto=format&fit=crop&w=600&q=80",
                        Status = CourseStatus.RegistrationOpen,
                        CreatedAt = DateTime.UtcNow
                    },
                    new()
                    {
                        Name = "Data Science",
                        Category = "Süni İntellekt & Data",
                        Description = "Böyük həcmli məlumatların emalı, maşın öyrənməsi (Machine Learning) modellərinin qurulması və süni intellekt əsaslı proqnozlaşdırma həlləri.",
                        LessonDays = "B.ertəsi - Cümə / Şənbə",
                        ImagePath = "https://images.unsplash.com/photo-1551288049-bebda4e38f71?auto=format&fit=crop&w=600&q=80",
                        Status = CourseStatus.RegistrationOpen,
                        CreatedAt = DateTime.UtcNow
                    },
                    new()
                    {
                        Name = "Data Analitika",
                        Category = "Analitika",
                        Description = "Məlumatların toplanması, təmizlənməsi, vizuallaşdırılması və biznes qərarlarının qəbulu üçün dəqiq analitik hesabatların hazırlanması.",
                        LessonDays = "B.ertəsi - Cümə / Şənbə",
                        ImagePath = "https://images.unsplash.com/photo-1460925895917-afdab827c52f?auto=format&fit=crop&w=600&q=80",
                        Status = CourseStatus.RegistrationOpen,
                        CreatedAt = DateTime.UtcNow
                    },
                    new()
                    {
                        Name = "Web for Kids",
                        Category = "Uşaqlar Üçün IT",
                        Description = "Məktəblilər üçün alqoritmik düşüncənin inkişafı, veb texnologiyaların əsasları və öz ilk interaktiv veb layihələrini hazırlamaq imkanı.",
                        LessonDays = "B.ertəsi - Cümə / Şənbə",
                        ImagePath = "https://images.unsplash.com/photo-1509062522246-3755977927d7?auto=format&fit=crop&w=600&q=80",
                        Status = CourseStatus.RegistrationOpen,
                        CreatedAt = DateTime.UtcNow
                    },
                    new()
                    {
                        Name = "IT Biznes Analitika",
                        Category = "Biznes & İdarəetmə",
                        Description = "Biznes tələblərinin müəyyən edilməsi, texniki tapşırıqların (SRS) yazılması və müştəri ilə proqramçı komanda arasında effektiv körpü qurulması.",
                        LessonDays = "B.ertəsi - Cümə / Şənbə",
                        ImagePath = "https://images.unsplash.com/photo-1552664730-d307ca884978?auto=format&fit=crop&w=600&q=80",
                        Status = CourseStatus.RegistrationOpen,
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await context.Courses.AddRangeAsync(sampleCourses);
                await context.SaveChangesAsync();
            }

            // 4. Seed Initial Teachers if none exist
            if (!await context.Teachers.AnyAsync())
            {
                var initialTeachers = new List<Teacher>
                {
                    new()
                    {
                        FullName = "Əli Cabbarov",
                        Specialty = "Data Analitika",
                        Bio = "Məlumatların toplanması, təmizlənməsi, vizuallaşdırılması və biznes qərarlarının qəbulu üçün analitik hesabatların hazırlanması üzrə təlimçi.",
                        ImagePath = "assets/images/teachers/ali-cabbarov.jpg",
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow
                    },
                    new()
                    {
                        FullName = "Ramil Məmmədli",
                        Specialty = "Web for Kids",
                        Bio = "Məktəblilər üçün alqoritmik düşüncənin inkişafı, veb texnologiyaların əsasları və öz ilk interaktiv veb layihələrini sıfırdan hazırlamaq üzrə təlimçi.",
                        ImagePath = "assets/images/teachers/ramil-memmedli.jpg",
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow
                    },
                    new()
                    {
                        FullName = "Hüseyn Həsənli",
                        Specialty = "Full-stack Proqramlaşdırma (AI ilə)",
                        Bio = "IT sahəsində 10+ illik təcrübəyə malik Full-stack proqramçı (7 il C#/.NET Core API, 3 il Java/Spring Boot). MSSQL, Oracle və PostgreSQL verilənlər bazaları üzrə real layihə təcrübəsini tələbələrə praktiki şəkildə öyrədir.",
                        ImagePath = "assets/images/teachers/huseyn-hesenli.jpg",
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await context.Teachers.AddRangeAsync(initialTeachers);
                await context.SaveChangesAsync();
            }
            else
            {
                var ali = await context.Teachers.FirstOrDefaultAsync(t => t.FullName == "Əli Cabbarov" && !t.IsDeleted);
                if (ali != null && (ali.Specialty == "Full-stack Proqramlaşdırma (AI ilə)" || ali.Specialty == "Data Science"))
                {
                    ali.Specialty = "Data Analitika";
                    ali.Bio = "Məlumatların toplanması, təmizlənməsi, vizuallaşdırılması və biznes qərarlarının qəbulu üçün analitik hesabatların hazırlanması üzrə təlimçi.";
                }

                var ramil = await context.Teachers.FirstOrDefaultAsync(t => t.FullName == "Ramil Məmmədli" && !t.IsDeleted);
                if (ramil != null && ramil.Specialty == "Full-stack Proqramlaşdırma (AI ilə)")
                {
                    ramil.Specialty = "Web for Kids";
                    ramil.Bio = "Məktəblilər üçün alqoritmik düşüncənin inkişafı, veb texnologiyaların əsasları və öz ilk interaktiv veb layihələrini sıfırdan hazırlamaq üzrə təlimçi.";
                }

                var huseyn = await context.Teachers.FirstOrDefaultAsync(t => t.FullName == "Hüseyn Həsənli" && !t.IsDeleted);
                const string huseynBio = "IT sahəsində 10+ illik təcrübəyə malik Full-stack proqramçı (7 il C#/.NET Core API, 3 il Java/Spring Boot). MSSQL, Oracle və PostgreSQL verilənlər bazaları üzrə real layihə təcrübəsini tələbələrə praktiki şəkildə öyrədir.";
                if (huseyn == null)
                {
                    await context.Teachers.AddAsync(new Teacher
                    {
                        FullName = "Hüseyn Həsənli",
                        Specialty = "Full-stack Proqramlaşdırma (AI ilə)",
                        Bio = huseynBio,
                        ImagePath = "assets/images/teachers/huseyn-hesenli.jpg",
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    huseyn.Bio = huseynBio;
                }

                var revan = await context.Teachers.FirstOrDefaultAsync(t => t.FullName == "Rəvan Umudov" && !t.IsDeleted);
                const string revanBio = "Full-stack proqramlaşdırma (C#, ASP.NET Core, React, JavaScript) üzrə 2 illik təcrübəyə malik mütəxəssis. PostgreSQL və MSSQL verilənlər bazaları daxil olmaqla, sıfırdan tətbiq hazırlanmasını tələbələrə praktiki olaraq öyrədir.";
                if (revan == null)
                {
                    await context.Teachers.AddAsync(new Teacher
                    {
                        FullName = "Rəvan Umudov",
                        Specialty = "Full-stack Proqramlaşdırma (AI ilə)",
                        Bio = revanBio,
                        ImagePath = "assets/images/teachers/revan-umudov.jpg",
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                else if (string.IsNullOrWhiteSpace(revan.ImagePath) || revan.ImagePath.StartsWith("/uploads/"))
                {
                    revan.ImagePath = "assets/images/teachers/revan-umudov.jpg";
                }

                await context.SaveChangesAsync();
            }

            // 5. Seed Initial Specialties if none exist
            if (!await context.Specialties.AnyAsync())
            {
                var defaultSpecialties = new List<Specialty>
                {
                    new() { Name = "Full-stack Proqramlaşdırma (AI ilə)", CreatedAt = DateTime.UtcNow },
                    new() { Name = "Mobil Proqramlaşdırma", CreatedAt = DateTime.UtcNow },
                    new() { Name = "Data Science", CreatedAt = DateTime.UtcNow },
                    new() { Name = "Data Analitika", CreatedAt = DateTime.UtcNow },
                    new() { Name = "Web for Kids", CreatedAt = DateTime.UtcNow },
                    new() { Name = "IT Biznes Analitika", CreatedAt = DateTime.UtcNow }
                };

                await context.Specialties.AddRangeAsync(defaultSpecialties);
                await context.SaveChangesAsync();
            }
        }
    }
}
