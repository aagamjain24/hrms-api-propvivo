using HRMS.Core.Postgres.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PerformanceFeature.Application.Repository;

namespace PerformanceFeature.Infrastructure
{
    public static class ConfigureServiceExtension
    {
        public static IServiceCollection AddPerformanceDependency(this IServiceCollection services, IConfiguration configuration)
        {
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, GoalEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, ReviewEntityConfigurator>());
            services.AddScoped<IGoalRepository, GoalRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            return services;
        }
    }
}
