using HRMS.Shared.Application.DTOs;

namespace PerformanceFeature.Application.DTO
{
    public class CreateGoalResponse { public string? GoalId { get; set; } }
    public class UpdateGoalResponse { public string? GoalId { get; set; } }
    public class DeleteGoalResponse { public string? GoalId { get; set; } }

    public class GetAllGoalsItem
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
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllGoalsResponse
    {
        public List<GetAllGoalsItem>? Goals { get; set; }
    }
}
