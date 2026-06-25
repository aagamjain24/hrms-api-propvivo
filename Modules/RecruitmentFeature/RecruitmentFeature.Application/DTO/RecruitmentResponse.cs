using HRMS.Shared.Application.DTOs;

namespace RecruitmentFeature.Application.DTO
{
    // Job Posting responses
    public class CreateJobPostingResponse { public string? JobPostingId { get; set; } }
    public class UpdateJobPostingResponse { public string? JobPostingId { get; set; } }
    public class DeleteJobPostingResponse { public string? JobPostingId { get; set; } }

    public class GetAllJobPostingsItem
    {
        public string? JobPostingId { get; set; }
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
        public string? Status { get; set; }
        public DateTime? PostedOn { get; set; }
        public DateTime? ClosingDate { get; set; }
        public string? HiringManagerId { get; set; }
        public string? HiringManagerName { get; set; }
        public int? OpenPositions { get; set; }
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllJobPostingsResponse { public List<GetAllJobPostingsItem>? JobPostings { get; set; } }

    // Job Application responses
    public class CreateJobApplicationResponse { public string? ApplicationId { get; set; } }
    public class UpdateJobApplicationResponse { public string? ApplicationId { get; set; } }
    public class AdvanceApplicationResponse { public string? ApplicationId { get; set; } public string? Status { get; set; } }
    public class DeleteJobApplicationResponse { public string? ApplicationId { get; set; } }

    public class GetAllJobApplicationsItem
    {
        public string? ApplicationId { get; set; }
        public string? JobPostingId { get; set; }
        public string? JobPostingTitle { get; set; }
        public string? CandidateName { get; set; }
        public string? CandidateEmail { get; set; }
        public string? CandidatePhone { get; set; }
        public string? ResumeUrl { get; set; }
        public string? CoverLetterUrl { get; set; }
        public string? Source { get; set; }
        public DateTime? AppliedOn { get; set; }
        public string? Status { get; set; }
        public DateTime? InterviewDate { get; set; }
        public decimal? OfferedSalary { get; set; }
        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllJobApplicationsResponse { public List<GetAllJobApplicationsItem>? Applications { get; set; } }
}
