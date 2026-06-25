using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using LeaveFeature.Application.DTO;

namespace LeaveFeature.GraphQL
{
    [ExtendObjectType(typeof(Mutation))]
    public class LeaveMutation
    {
        public LeaveMutation() { }

        [GraphQLName("createLeaveRequest")]
        public async Task<BaseResponse<CreateLeaveResponse>> CreateLeaveRequestAsync(CreateLeaveRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("updateLeaveRequest")]
        public async Task<BaseResponse<UpdateLeaveResponse>> UpdateLeaveRequestAsync(UpdateLeaveRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("approveLeaveRequest")]
        public async Task<BaseResponse<ApproveLeaveResponse>> ApproveLeaveRequestAsync(ApproveLeaveRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }

        [GraphQLName("deleteLeaveRequest")]
        public async Task<BaseResponse<DeleteLeaveResponse>> DeleteLeaveRequestAsync(DeleteLeaveRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }
    }
}
