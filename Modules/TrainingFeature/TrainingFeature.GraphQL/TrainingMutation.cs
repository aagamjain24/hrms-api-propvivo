using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using TrainingFeature.Application.DTO;

namespace TrainingFeature.GraphQL
{
    [ExtendObjectType(typeof(Mutation))]
    public class TrainingMutation
    {
        [GraphQLName("createTraining")]
        public async Task<BaseResponse<CreateTrainingResponse>> CreateTrainingAsync(CreateTrainingRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("updateTraining")]
        public async Task<BaseResponse<UpdateTrainingResponse>> UpdateTrainingAsync(UpdateTrainingRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("completeTraining")]
        public async Task<BaseResponse<CompleteTrainingResponse>> CompleteTrainingAsync(CompleteTrainingRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("updateTrainingStatus")]
        public async Task<BaseResponse<UpdateTrainingStatusResponse>> UpdateTrainingStatusAsync(UpdateTrainingStatusRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("deleteTraining")]
        public async Task<BaseResponse<DeleteTrainingResponse>> DeleteTrainingAsync(DeleteTrainingRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);
    }
}
