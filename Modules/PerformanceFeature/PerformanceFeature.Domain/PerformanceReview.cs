using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace PerformanceFeature.Domain
{
    public class PerformanceReview : BaseEntity
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ReviewerId { get; set; }
        public string? ReviewerName { get; set; }
        public DateTime? ReviewPeriodStart { get; set; }
        public DateTime? ReviewPeriodEnd { get; set; }
        public string? ReviewType { get; set; }         // Annual, Mid-Year, Quarterly, Probation
        public decimal? OverallRating { get; set; }     // 1-5
        public decimal? PerformanceScore { get; set; }  // 0-100
        public string? Strengths { get; set; }
        public string? AreasOfImprovement { get; set; }
        public string? Comments { get; set; }
        public string? Status { get; set; }             // Draft, Submitted, Acknowledged
        public DateTime? AcknowledgedOn { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
