using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace PerformanceFeature.Application.DTO
{
    public interface IReviewIdDto { string? ReviewId { get; set; } }

    public class CreateReviewDto
    {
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
    }

    public class CreateReviewRequest : ExecutionRequest, IRequest<BaseResponse<CreateReviewResponse>>
    {
        public CreateReviewDto? RequestParam { get; set; }
    }

    public class UpdateReviewDto : IReviewIdDto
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
    }

    public class UpdateReviewRequest : ExecutionRequest, IRequest<BaseResponse<UpdateReviewResponse>>
    {
        public UpdateReviewDto? RequestParam { get; set; }
    }

    public class AcknowledgeReviewDto : IReviewIdDto { public string? ReviewId { get; set; } }

    public class AcknowledgeReviewRequest : ExecutionRequest, IRequest<BaseResponse<AcknowledgeReviewResponse>>
    {
        public AcknowledgeReviewDto? RequestParam { get; set; }
    }

    public class DeleteReviewDto : IReviewIdDto { public string? ReviewId { get; set; } }

    public class DeleteReviewRequest : ExecutionRequest, IRequest<BaseResponse<DeleteReviewResponse>>
    {
        public DeleteReviewDto? RequestParam { get; set; }
    }

    public class GetAllReviewsDto
    {
        public string? ReviewId { get; set; }
        public string? EmployeeId { get; set; }
        public string? Status { get; set; }
        public string? ReviewType { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetAllReviewsRequest : Request, IRequest<BaseResponsePagination<GetAllReviewsResponse>>
    {
        public GetAllReviewsDto? RequestParam { get; set; }
    }
}
