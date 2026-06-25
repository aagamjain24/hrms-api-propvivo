using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace TrainingFeature.Domain
{
    public class TrainingRecord : BaseEntity
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ProgramTitle { get; set; }
        public string? Category { get; set; }        // Technical, Soft Skills, Compliance, Leadership, Onboarding, Safety, Other
        public string? TrainerName { get; set; }
        public string? TrainerType { get; set; }     // Internal, External
        public string? Mode { get; set; }            // Online, In-Person, Hybrid
        public string? Venue { get; set; }           // location or platform URL
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? DurationHours { get; set; }
        public string? Status { get; set; }          // Planned, Enrolled, Ongoing, Completed, Dropped, Cancelled
        public decimal? Score { get; set; }          // 0-100
        public decimal? PassingScore { get; set; }   // minimum passing score
        public string? CertificateUrl { get; set; }
        public DateTime? CompletedOn { get; set; }
        public string? Feedback { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
