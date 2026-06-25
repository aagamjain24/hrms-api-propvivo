using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using RecruitmentFeature.Application.DTO;

namespace RecruitmentFeature.GraphQL
{
    [ExtendObjectType(typeof(Mutation))]
    public class RecruitmentMutation
    {
        [GraphQLName("createJobPosting")]
        public async Task<BaseResponse<CreateJobPostingResponse>> CreateJobPostingAsync(CreateJobPostingRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("updateJobPosting")]
        public async Task<BaseResponse<UpdateJobPostingResponse>> UpdateJobPostingAsync(UpdateJobPostingRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("deleteJobPosting")]
        public async Task<BaseResponse<DeleteJobPostingResponse>> DeleteJobPostingAsync(DeleteJobPostingRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("createJobApplication")]
        public async Task<BaseResponse<CreateJobApplicationResponse>> CreateJobApplicationAsync(CreateJobApplicationRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("updateJobApplication")]
        public async Task<BaseResponse<UpdateJobApplicationResponse>> UpdateJobApplicationAsync(UpdateJobApplicationRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("advanceApplication")]
        public async Task<BaseResponse<AdvanceApplicationResponse>> AdvanceApplicationAsync(AdvanceApplicationRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("deleteJobApplication")]
        public async Task<BaseResponse<DeleteJobApplicationResponse>> DeleteJobApplicationAsync(DeleteJobApplicationRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);
    }
}
