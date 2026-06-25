using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveFeature.GraphQL
{
    public static class LeavesGraphQLExtensions
    {
        public static IRequestExecutorBuilder AddLeavesGraphQL(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTypeExtension<LeaveMutation>()
                .AddTypeExtension<LeaveQuery>();
        }
    }
}
