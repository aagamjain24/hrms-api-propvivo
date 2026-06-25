using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace PerformanceFeature.Domain
{
    public class PerformanceGoal : BaseEntity
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }           // Personal, Team, Organizational
        public string? Priority { get; set; }           // High, Medium, Low
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? CompletionPercentage { get; set; }
        public string? Status { get; set; }             // Not Started, In Progress, Completed, Cancelled
        public string? ReviewCycle { get; set; }        // Q1, Q2, Q3, Q4, Annual
        public string? Notes { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
