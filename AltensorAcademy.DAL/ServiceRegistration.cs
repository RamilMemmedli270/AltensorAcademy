using AltensorAcademy.DAL.Data;
using AltensorAcademy.DAL.Repositories.Implementations;
using AltensorAcademy.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AltensorAcademy.DAL
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddDataAccessServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ICourseApplicationRepository, CourseApplicationRepository>();
            services.AddScoped<ITeacherRepository, TeacherRepository>();

            return services;
        }
    }
}
