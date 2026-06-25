using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace RecruitmentFeature.Domain
{
    public class JobPosting : BaseEntity
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Location { get; set; }
        public string? EmploymentType { get; set; }   // Full-time, Part-time, Contract, Internship, Freelance
        public string? Description { get; set; }
        public string? Requirements { get; set; }
        public string? Responsibilities { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string? Currency { get; set; }
        public string? Status { get; set; }           // Draft, Open, Closed, On Hold
        public DateTime? PostedOn { get; set; }
        public DateTime? ClosingDate { get; set; }
        public string? HiringManagerId { get; set; }
        public string? HiringManagerName { get; set; }
        public int? OpenPositions { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
