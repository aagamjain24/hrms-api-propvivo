using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseFeature.GraphQL
{
    public static class ExpensesGraphQLExtensions
    {
        public static IRequestExecutorBuilder AddExpensesGraphQL(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTypeExtension<ExpenseMutation>()
                .AddTypeExtension<ExpenseQuery>();
        }
    }
}
