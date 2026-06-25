using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace RecruitmentFeature.Application.DTO
{
    // ── Job Posting ──────────────────────────────────────────────────────────────

    public class CreateJobPostingDto
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Location { get; set; }
        public string? EmploymentType { get; set; }
        public string? Description { get; set; }
        public string? Requirements { get; set; }
        public string? Responsibilities { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string? Currency { get; set; }
        public DateTime? ClosingDate { get; set; }
        public string? HiringManagerId { get; set; }
        public string? HiringManagerName { get; set; }
        public int? OpenPositions { get; set; }
    }

    public class CreateJobPostingRequest : ExecutionRequest, IRequest<BaseResponse<CreateJobPostingResponse>>
    {
        public CreateJobPostingDto? RequestParam { get; set; }
    }

    public class UpdateJobPostingDto : CreateJobPostingDto
    {
        public string? JobPostingId { get; set; }
        public string? Status { get; set; }
    }

    public class UpdateJobPostingRequest : ExecutionRequest, IRequest<BaseResponse<UpdateJobPostingResponse>>
    {
        public UpdateJobPostingDto? RequestParam { get; set; }
    }

    public class DeleteJobPostingDto { public string? JobPostingId { get; set; } }

    public class DeleteJobPostingRequest : ExecutionRequest, IRequest<BaseResponse<DeleteJobPostingResponse>>
    {
        public DeleteJobPostingDto? RequestParam { get; set; }
    }

    public class GetAllJobPostingsDto
    {
        public string? JobPostingId { get; set; }
        public string? Status { get; set; }
        public string? Department { get; set; }
        public string? EmploymentType { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetAllJobPostingsRequest : Request, IRequest<BaseResponsePagination<GetAllJobPostingsResponse>>
    {
        public GetAllJobPostingsDto? RequestParam { get; set; }
    }

    // ── Job Application ───────────────────────────────────────────────────────────

    public class CreateJobApplicationDto
    {
        public string? JobPostingId { get; set; }
        public string? JobPostingTitle { get; set; }
        public string? CandidateName { get; set; }
        public string? CandidateEmail { get; set; }
        public string? CandidatePhone { get; set; }
        public string? ResumeUrl { get; set; }
        public string? CoverLetterUrl { get; set; }
        public string? Source { get; set; }
        public string? Notes { get; set; }
    }

    public class CreateJobApplicationRequest : ExecutionRequest, IRequest<BaseResponse<CreateJobApplicationResponse>>
    {
        public CreateJobApplicationDto? RequestParam { get; set; }
    }

    public class UpdateJobApplicationDto : CreateJobApplicationDto
    {
        public string? ApplicationId { get; set; }
    }

    public class UpdateJobApplicationRequest : ExecutionRequest, IRequest<BaseResponse<UpdateJobApplicationResponse>>
    {
        public UpdateJobApplicationDto? RequestParam { get; set; }
    }

    public class AdvanceApplicationDto
    {
        public string? ApplicationId { get; set; }
        public string? Status { get; set; }          // Screening, Interview, Offer Extended, Hired, Rejected, Withdrawn
        public DateTime? InterviewDate { get; set; }
        public decimal? OfferedSalary { get; set; }
        public string? RejectionReason { get; set; }
        public string? Notes { get; set; }
    }

    public class AdvanceApplicationRequest : ExecutionRequest, IRequest<BaseResponse<AdvanceApplicationResponse>>
    {
        public AdvanceApplicationDto? RequestParam { get; set; }
    }

    public class DeleteJobApplicationDto { public string? ApplicationId { get; set; } }

    public class DeleteJobApplicationRequest : ExecutionRequest, IRequest<BaseResponse<DeleteJobApplicationResponse>>
    {
        public DeleteJobApplicationDto? RequestParam { get; set; }
    }

    public class GetAllJobApplicationsDto
    {
        public string? ApplicationId { get; set; }
        public string? JobPostingId { get; set; }
        public string? Status { get; set; }
        public string? Source { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetAllJobApplicationsRequest : Request, IRequest<BaseResponsePagination<GetAllJobApplicationsResponse>>
    {
        public GetAllJobApplicationsDto? RequestParam { get; set; }
    }
}
