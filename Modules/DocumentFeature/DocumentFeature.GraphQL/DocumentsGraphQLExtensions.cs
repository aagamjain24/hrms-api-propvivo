using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentFeature.GraphQL
{
    public static class DocumentsGraphQLExtensions
    {
        public static IRequestExecutorBuilder AddDocumentsGraphQL(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTypeExtension<DocumentMutation>()
                .AddTypeExtension<DocumentQuery>();
        }
    }
}
