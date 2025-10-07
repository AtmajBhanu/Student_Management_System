using Microsoft.Extensions.DependencyInjection;

namespace StudentManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>cfg.RegisterServicesFromAssembly(typeof(CreateCourseCommand).Assembly));
            return services;
        }
    }
}
