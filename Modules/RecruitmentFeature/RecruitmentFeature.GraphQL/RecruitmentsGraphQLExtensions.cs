using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RecruitmentFeature.GraphQL
{
    public static class RecruitmentsGraphQLExtensions
    {
        public static IRequestExecutorBuilder AddRecruitmentsGraphQL(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTypeExtension<RecruitmentMutation>()
                .AddTypeExtension<RecruitmentQuery>();
        }
    }
}
