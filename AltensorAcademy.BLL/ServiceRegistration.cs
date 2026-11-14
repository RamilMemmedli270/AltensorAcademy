using AltensorAcademy.BLL.Services.Implementations;
using AltensorAcademy.BLL.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AltensorAcademy.BLL
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<ITeacherService, TeacherService>();
            services.AddScoped<ICourseApplicationService, CourseApplicationService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IEmailService, EmailService>();

            return services;
        }
    }
}
