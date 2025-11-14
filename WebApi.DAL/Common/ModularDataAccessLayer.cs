namespace WebApi.DAL.Common
{
    public static class ModularDataAccessLayer
    {

        public static IServiceCollection AddBussinessInDAL(this IServiceCollection services)
        {
            services.AddScoped<IStudentRepo, StudentRepo>();
            services.AddScoped<ICourseRepo, CourseRepo>();
            return services;
        }
    }
}
