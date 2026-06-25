using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using PerformanceFeature.Application.DTO;

namespace PerformanceFeature.GraphQL
{
    [ExtendObjectType(typeof(Query))]
    public class PerformanceQuery
    {
        [GraphQLName("getAllGoals")]
        public async Task<BaseResponsePagination<GetAllGoalsResponse>> GetAllGoalsAsync(GetAllGoalsRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("getAllReviews")]
        public async Task<BaseResponsePagination<GetAllReviewsResponse>> GetAllReviewsAsync(GetAllReviewsRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);
    }
}
