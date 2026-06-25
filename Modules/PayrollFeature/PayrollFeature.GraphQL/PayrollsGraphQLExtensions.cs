using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PayrollFeature.GraphQL
{
    public static class PayrollsGraphQLExtensions
    {
        public static IRequestExecutorBuilder AddPayrollsGraphQL(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTypeExtension<PayrollMutation>()
                .AddTypeExtension<PayrollQuery>();
        }
    }
}
