using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using PerformanceFeature.Application.DTO;

namespace PerformanceFeature.GraphQL
{
    [ExtendObjectType(typeof(Mutation))]
    public class PerformanceMutation
    {
        [GraphQLName("createGoal")]
        public async Task<BaseResponse<CreateGoalResponse>> CreateGoalAsync(CreateGoalRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("updateGoal")]
        public async Task<BaseResponse<UpdateGoalResponse>> UpdateGoalAsync(UpdateGoalRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("deleteGoal")]
        public async Task<BaseResponse<DeleteGoalResponse>> DeleteGoalAsync(DeleteGoalRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("createReview")]
        public async Task<BaseResponse<CreateReviewResponse>> CreateReviewAsync(CreateReviewRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("updateReview")]
        public async Task<BaseResponse<UpdateReviewResponse>> UpdateReviewAsync(UpdateReviewRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("acknowledgeReview")]
        public async Task<BaseResponse<AcknowledgeReviewResponse>> AcknowledgeReviewAsync(AcknowledgeReviewRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("deleteReview")]
        public async Task<BaseResponse<DeleteReviewResponse>> DeleteReviewAsync(DeleteReviewRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);
    }
}
