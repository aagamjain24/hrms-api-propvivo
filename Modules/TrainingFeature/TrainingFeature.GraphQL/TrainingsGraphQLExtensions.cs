using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TrainingFeature.GraphQL
{
    public static class TrainingsGraphQLExtensions
    {
        public static IRequestExecutorBuilder AddTrainingsGraphQL(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTypeExtension<TrainingMutation>()
                .AddTypeExtension<TrainingQuery>();
        }
    }
}
