using TodoFeature.Infrastructure;
using EmployeeFeature.Infrastructure;
using AttendanceFeature.Infrastructure;
using LeaveFeature.Infrastructure;
using DocumentFeature.Infrastructure;
using PayrollFeature.Infrastructure;
using PerformanceFeature.Infrastructure;
using ExpenseFeature.Infrastructure;
using TrainingFeature.Infrastructure;
using RecruitmentFeature.Infrastructure;

namespace HRMS.API.RegisterDependencies
{
    public static class RepositoryRegistration
    {
        public static IServiceCollection AddModulesDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTodoDependency(configuration);
            services.AddEmployeeDependency(configuration);
            services.AddAttendanceDependency(configuration);
            services.AddLeaveDependency(configuration);
            services.AddDocumentDependency(configuration);
            services.AddPayrollDependency(configuration);
            services.AddPerformanceDependency(configuration);
            services.AddExpenseDependency(configuration);
            services.AddTrainingDependency(configuration);
            services.AddRecruitmentDependency(configuration);
            return services;
        }
    }
}
