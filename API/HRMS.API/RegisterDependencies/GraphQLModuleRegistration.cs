using HotChocolate.Execution.Configuration;
using TodoFeature.GraphQL;
using EmployeeFeature.GraphQL;
using AttendanceFeature.GraphQL;
using LeaveFeature.GraphQL;
using DocumentFeature.GraphQL;
using PayrollFeature.GraphQL;
using PerformanceFeature.GraphQL;
using ExpenseFeature.GraphQL;
using TrainingFeature.GraphQL;
using RecruitmentFeature.GraphQL;

namespace HRMS.API.RegisterDependencies
{
    public static class GraphQLModuleRegistration
    {
        public static IRequestExecutorBuilder AddGraphQLModules(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTodosGraphQL()
                .AddEmployeesGraphQL()
                .AddAttendancesGraphQL()
                .AddLeavesGraphQL()
                .AddDocumentsGraphQL()
                .AddPayrollsGraphQL()
                .AddPerformanceGraphQL()
                .AddExpensesGraphQL()
                .AddTrainingsGraphQL()
                .AddRecruitmentsGraphQL();
        }
    }
}
