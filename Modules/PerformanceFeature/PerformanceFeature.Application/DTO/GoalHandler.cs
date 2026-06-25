using AutoMapper;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using PerformanceFeature.Application.Repository;
using PerformanceFeature.Domain;

namespace PerformanceFeature.Application.DTO
{
    public class CreateGoalHandler : IRequestHandler<CreateGoalRequest, BaseResponse<CreateGoalResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IGoalRepository _goalRepository;
        public CreateGoalHandler(IMapper mapper, IGoalRepository goalRepository) { _mapper = mapper; _goalRepository = goalRepository; }

        public async Task<BaseResponse<CreateGoalResponse>> Handle(CreateGoalRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var goal = _mapper.Map<PerformanceGoal>(request.RequestParam);
            goal = await _goalRepository.AddItemAsync(goal);
            return new BaseResponse<CreateGoalResponse> { Data = new CreateGoalResponse { GoalId = goal?.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Insert, "Goal"), Success = true };
        }
    }

    public sealed class GetAllGoalsHandler : IRequestHandler<GetAllGoalsRequest, BaseResponsePagination<GetAllGoalsResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IGoalRepository _goalRepository;
        public GetAllGoalsHandler(IGoalRepository goalRepository, IMapper mapper) { _mapper = mapper; _goalRepository = goalRepository; }

        public async Task<BaseResponsePagination<GetAllGoalsResponse>> Handle(GetAllGoalsRequest request, CancellationToken cancellationToken)
        {
            if (request == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var response = new BaseResponsePagination<GetAllGoalsResponse>();
            (var goals, int count) = await _goalRepository.GetAllGoalsWithCountAsync(request);
            if (goals != null && goals.Any())
            {
                var data = _mapper.Map<IReadOnlyList<PerformanceGoal>, IReadOnlyList<GetAllGoalsItem>>(goals.ToList());
                response.Data = new GetAllGoalsResponse { Goals = data.ToList() };
                if (request.PageCriteria != null && request.PageCriteria.EnablePage)
                    response.Meta = new Meta { Skip = request.PageCriteria.Skip, Take = request.PageCriteria.PageSize, TotalCount = count };
            }
            response.Success = true; response.StatusCode = StatusCodes.Status200OK;
            return response;
        }
    }

    public sealed class UpdateGoalHandler : IRequestHandler<UpdateGoalRequest, BaseResponse<UpdateGoalResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IGoalRepository _goalRepository;
        public UpdateGoalHandler(IMapper mapper, IGoalRepository goalRepository) { _mapper = mapper; _goalRepository = goalRepository; }

        public async Task<BaseResponse<UpdateGoalResponse>> Handle(UpdateGoalRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _goalRepository.GetGoalAsync(new GetAllGoalsRequest { RequestParam = new GetAllGoalsDto { GoalId = request.RequestParam.GoalId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Goal"));
            var goal = _mapper.Map<PerformanceGoal>(request.RequestParam);
            goal.UserContext = existing.UserContext; goal.CreatedOn = existing.CreatedOn;
            goal.CreatedByUserId = existing.CreatedByUserId; goal.CreatedByUserName = existing.CreatedByUserName;
            await _goalRepository.UpdateItemAsync(existing.Id, goal);
            return new BaseResponse<UpdateGoalResponse> { Data = new UpdateGoalResponse { GoalId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Update, "Goal"), Success = true };
        }
    }

    public sealed class DeleteGoalHandler : IRequestHandler<DeleteGoalRequest, BaseResponse<DeleteGoalResponse>>
    {
        private readonly IGoalRepository _goalRepository;
        public DeleteGoalHandler(IGoalRepository goalRepository) { _goalRepository = goalRepository; }

        public async Task<BaseResponse<DeleteGoalResponse>> Handle(DeleteGoalRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _goalRepository.GetGoalAsync(new GetAllGoalsRequest { RequestParam = new GetAllGoalsDto { GoalId = request.RequestParam.GoalId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Goal"));
            await _goalRepository.DeleteItemAsync(existing.Id);
            return new BaseResponse<DeleteGoalResponse> { Data = new DeleteGoalResponse { GoalId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Delete, "Goal"), Success = true };
        }
    }
}
