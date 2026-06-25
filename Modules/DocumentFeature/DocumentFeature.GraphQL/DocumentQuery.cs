using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using DocumentFeature.Application.DTO;

namespace DocumentFeature.GraphQL
{
    [ExtendObjectType(typeof(Query))]
    public class DocumentQuery
    {
        public DocumentQuery() { }

        [GraphQLName("getAllDocuments")]
        public async Task<BaseResponsePagination<GetAllDocumentsResponse>> GetAllDocumentsAsync(GetAllDocumentsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }
    }
}
