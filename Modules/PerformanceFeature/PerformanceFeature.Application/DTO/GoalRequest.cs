using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace PerformanceFeature.Application.DTO
{
    public interface IGoalIdDto { string? GoalId { get; set; } }

    public class CreateGoalDto
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Priority { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? ReviewCycle { get; set; }
        public string? Notes { get; set; }
    }

    public class CreateGoalRequest : ExecutionRequest, IRequest<BaseResponse<CreateGoalResponse>>
    {
        public CreateGoalDto? RequestParam { get; set; }
    }

    public class UpdateGoalDto : IGoalIdDto
    {
        public string? GoalId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Priority { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? CompletionPercentage { get; set; }
        public string? Status { get; set; }
        public string? ReviewCycle { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateGoalRequest : ExecutionRequest, IRequest<BaseResponse<UpdateGoalResponse>>
    {
        public UpdateGoalDto? RequestParam { get; set; }
    }

    public class DeleteGoalDto : IGoalIdDto { public string? GoalId { get; set; } }

    public class DeleteGoalRequest : ExecutionRequest, IRequest<BaseResponse<DeleteGoalResponse>>
    {
        public DeleteGoalDto? RequestParam { get; set; }
    }

    public class GetAllGoalsDto
    {
        public string? GoalId { get; set; }
        public string? EmployeeId { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? ReviewCycle { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetAllGoalsRequest : Request, IRequest<BaseResponsePagination<GetAllGoalsResponse>>
    {
        public GetAllGoalsDto? RequestParam { get; set; }
    }
}
