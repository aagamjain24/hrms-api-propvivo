using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AttendanceFeature.GraphQL
{
    public static class AttendancesGraphQLExtensions
    {
        public static IRequestExecutorBuilder AddAttendancesGraphQL(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTypeExtension<AttendanceMutation>()
                .AddTypeExtension<AttendanceQuery>();
        }
    }
}
