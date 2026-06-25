using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace DocumentFeature.Domain
{
    public class EmployeeDocument : BaseEntity
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? DocName { get; set; }
        public string? DocCategory { get; set; }    // ID Proof, Offer Letter, Experience Letter, Payslip, Resume, Certificate, Other
        public string? FileUrl { get; set; }
        public long? FileSizeBytes { get; set; }
        public string? FileExtension { get; set; }  // .pdf, .jpg, .png etc.
        public string? UploadedBy { get; set; }
        public DateTime? UploadedOn { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; }          // Active, Expired, Archived
        public string? Description { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
