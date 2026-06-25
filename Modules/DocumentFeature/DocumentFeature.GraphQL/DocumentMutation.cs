using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using DocumentFeature.Application.DTO;

namespace DocumentFeature.GraphQL
{
    [ExtendObjectType(typeof(Mutation))]
    public class DocumentMutation
    {
        public DocumentMutation() { }

        [GraphQLName("createDocument")]
        public async Task<BaseResponse<CreateDocumentResponse>> CreateDocumentAsync(CreateDocumentRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("updateDocument")]
        public async Task<BaseResponse<UpdateDocumentResponse>> UpdateDocumentAsync(UpdateDocumentRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("deleteDocument")]
        public async Task<BaseResponse<DeleteDocumentResponse>> DeleteDocumentAsync(DeleteDocumentRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }
    }
}
