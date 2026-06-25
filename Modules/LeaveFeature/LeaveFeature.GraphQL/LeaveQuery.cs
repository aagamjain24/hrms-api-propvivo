using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using LeaveFeature.Application.DTO;

namespace LeaveFeature.GraphQL
{
    [ExtendObjectType(typeof(Query))]
    public class LeaveQuery
    {
        public LeaveQuery() { }

        [GraphQLName("getAllLeaveRequests")]
        public async Task<BaseResponsePagination<GetAllLeaveRequestsResponse>> GetAllLeaveRequestsAsync(GetAllLeaveRequestsRequest request, [Service] IMediator mediator)
        {
            return await mediator.Send(request);
        }
    }
}
