using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OnlineCoursesPlatForm.Application.Behaviors;
using System.Reflection;

namespace OnlineCoursesPlatForm.Application
{
    public static class ApplicationDependency
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
            services.AddValidatorsFromAssembly(assembly);
            services.AddAutoMapper(assembly);

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }
    }
}
