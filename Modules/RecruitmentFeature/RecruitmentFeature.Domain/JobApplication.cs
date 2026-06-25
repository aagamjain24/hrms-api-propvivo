using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace RecruitmentFeature.Domain
{
    public class JobApplication : BaseEntity
    {
        public string? JobPostingId { get; set; }
        public string? JobPostingTitle { get; set; }
        public string? CandidateName { get; set; }
        public string? CandidateEmail { get; set; }
        public string? CandidatePhone { get; set; }
        public string? ResumeUrl { get; set; }
        public string? CoverLetterUrl { get; set; }
        public string? Source { get; set; }           // LinkedIn, Referral, Direct, Job Board, Company Website, Other
        public DateTime? AppliedOn { get; set; }
        public string? Status { get; set; }           // Applied, Screening, Interview, Offer Extended, Hired, Rejected, Withdrawn
        public DateTime? InterviewDate { get; set; }
        public decimal? OfferedSalary { get; set; }
        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
