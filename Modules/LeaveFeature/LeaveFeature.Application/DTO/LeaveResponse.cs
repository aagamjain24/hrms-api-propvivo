using HRMS.Shared.Application.DTOs;

namespace LeaveFeature.Application.DTO
{
    public class CreateLeaveResponse
    {
        public string? LeaveRequestId { get; set; }
    }

    public class UpdateLeaveResponse
    {
        public string? LeaveRequestId { get; set; }
    }

    public class ApproveLeaveResponse
    {
        public string? LeaveRequestId { get; set; }
        public string? Status { get; set; }
    }

    public class DeleteLeaveResponse
    {
        public string? LeaveRequestId { get; set; }
    }

    public class GetAllLeaveRequestsItem
    {
        public string? LeaveRequestId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? LeaveType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? TotalDays { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }
        public int? ApprovalLevel { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApproverComment { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllLeaveRequestsResponse
    {
        public List<GetAllLeaveRequestsItem>? LeaveRequests { get; set; }
    }
}
