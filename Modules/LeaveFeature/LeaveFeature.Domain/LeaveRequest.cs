using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace LeaveFeature.Domain
{
    public class LeaveRequest : BaseEntity
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? LeaveType { get; set; }      // Casual, Sick, Annual, Maternity, Paternity, Unpaid
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? TotalDays { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }          // Pending, Approved, Rejected, Cancelled
        public int? ApprovalLevel { get; set; }      // 1=Manager, 2=ReportingManager, 3=HR
        public string? ApprovedBy { get; set; }
        public string? ApproverComment { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
