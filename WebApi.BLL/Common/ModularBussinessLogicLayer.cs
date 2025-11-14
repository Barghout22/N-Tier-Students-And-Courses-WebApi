using WebApi.BLL.JwtHandler;

namespace WebApi.BLL.Common
{
    public static class ModularBussinessLogicLayer
    {
        public static IServiceCollection AddBussinessInPL(this IServiceCollection services)
        {
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<ICourseService,CourseService>();
            services.AddScoped<JwtHandlerClass>();
            return services;
        }

    }
}
