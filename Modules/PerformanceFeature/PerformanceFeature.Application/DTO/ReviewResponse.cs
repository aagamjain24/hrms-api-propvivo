using HRMS.Shared.Application.DTOs;

namespace PerformanceFeature.Application.DTO
{
    public class CreateReviewResponse { public string? ReviewId { get; set; } }
    public class UpdateReviewResponse { public string? ReviewId { get; set; } }
    public class AcknowledgeReviewResponse { public string? ReviewId { get; set; } public string? Status { get; set; } }
    public class DeleteReviewResponse { public string? ReviewId { get; set; } }

    public class GetAllReviewsItem
    {
        public string? ReviewId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ReviewerId { get; set; }
        public string? ReviewerName { get; set; }
        public DateTime? ReviewPeriodStart { get; set; }
        public DateTime? ReviewPeriodEnd { get; set; }
        public string? ReviewType { get; set; }
        public decimal? OverallRating { get; set; }
        public decimal? PerformanceScore { get; set; }
        public string? Strengths { get; set; }
        public string? AreasOfImprovement { get; set; }
        public string? Comments { get; set; }
        public string? Status { get; set; }
        public DateTime? AcknowledgedOn { get; set; }
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllReviewsResponse
    {
        public List<GetAllReviewsItem>? Reviews { get; set; }
    }
}
