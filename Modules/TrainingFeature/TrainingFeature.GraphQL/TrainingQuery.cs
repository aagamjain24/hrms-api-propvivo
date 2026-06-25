using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using TrainingFeature.Application.DTO;

namespace TrainingFeature.GraphQL
{
    [ExtendObjectType(typeof(Query))]
    public class TrainingQuery
    {
        [GraphQLName("getAllTrainings")]
        public async Task<BaseResponsePagination<GetAllTrainingsResponse>> GetAllTrainingsAsync(GetAllTrainingsRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);
    }
}
