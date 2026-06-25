using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace LeaveFeature.Application.DTO
{
    public interface ILeaveIdDto
    {
        string? LeaveRequestId { get; set; }
    }

    public interface ILeavePayloadDto
    {
        string? EmployeeId { get; set; }
        string? EmployeeName { get; set; }
        string? LeaveType { get; set; }
        DateTime? FromDate { get; set; }
        DateTime? ToDate { get; set; }
        decimal? TotalDays { get; set; }
        string? Reason { get; set; }
    }

    public class CreateLeaveRequestDto : ILeavePayloadDto
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? LeaveType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? TotalDays { get; set; }
        public string? Reason { get; set; }
    }

    public class CreateLeaveRequest : ExecutionRequest, IRequest<BaseResponse<CreateLeaveResponse>>
    {
        public CreateLeaveRequestDto? RequestParam { get; set; }
    }

    public class UpdateLeaveRequestDto : ILeaveIdDto, ILeavePayloadDto
    {
        public string? LeaveRequestId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? LeaveType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? TotalDays { get; set; }
        public string? Reason { get; set; }
    }

    public class UpdateLeaveRequest : ExecutionRequest, IRequest<BaseResponse<UpdateLeaveResponse>>
    {
        public UpdateLeaveRequestDto? RequestParam { get; set; }
    }

    public class ApproveLeaveDto : ILeaveIdDto
    {
        public string? LeaveRequestId { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApproverComment { get; set; }
        public string? Action { get; set; }   // Approve, Reject
        public int? ApprovalLevel { get; set; }
    }

    public class ApproveLeaveRequest : ExecutionRequest, IRequest<BaseResponse<ApproveLeaveResponse>>
    {
        public ApproveLeaveDto? RequestParam { get; set; }
    }

    public class DeleteLeaveDto : ILeaveIdDto
    {
        public string? LeaveRequestId { get; set; }
    }

    public class DeleteLeaveRequest : ExecutionRequest, IRequest<BaseResponse<DeleteLeaveResponse>>
    {
        public DeleteLeaveDto? RequestParam { get; set; }
    }

    public class GetAllLeaveRequestsDto
    {
        public string? LeaveRequestId { get; set; }
        public string? EmployeeId { get; set; }
        public string? Status { get; set; }
        public string? LeaveType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetAllLeaveRequestsRequest : Request, IRequest<BaseResponsePagination<GetAllLeaveRequestsResponse>>
    {
        public GetAllLeaveRequestsDto? RequestParam { get; set; }
    }
}
