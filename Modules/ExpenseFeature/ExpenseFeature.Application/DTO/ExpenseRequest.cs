using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace ExpenseFeature.Application.DTO
{
    public interface IExpenseIdDto { string? ExpenseId { get; set; } }

    public interface IExpensePayloadDto
    {
        string? EmployeeId { get; set; }
        string? EmployeeName { get; set; }
        DateTime? ExpenseDate { get; set; }
        string? Category { get; set; }
        string? Description { get; set; }
        decimal? Amount { get; set; }
        string? Currency { get; set; }
        string? ReceiptUrl { get; set; }
        string? PaymentMode { get; set; }
        string? ProjectCode { get; set; }
    }

    public class CreateExpenseDto : IExpensePayloadDto
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? ExpenseDate { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public decimal? Amount { get; set; }
        public string? Currency { get; set; }
        public string? ReceiptUrl { get; set; }
        public string? PaymentMode { get; set; }
        public string? ProjectCode { get; set; }
    }

    public class CreateExpenseRequest : ExecutionRequest, IRequest<BaseResponse<CreateExpenseResponse>>
    {
        public CreateExpenseDto? RequestParam { get; set; }
    }

    public class UpdateExpenseDto : IExpenseIdDto, IExpensePayloadDto
    {
        public string? ExpenseId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? ExpenseDate { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public decimal? Amount { get; set; }
        public string? Currency { get; set; }
        public string? ReceiptUrl { get; set; }
        public string? PaymentMode { get; set; }
        public string? ProjectCode { get; set; }
    }

    public class UpdateExpenseRequest : ExecutionRequest, IRequest<BaseResponse<UpdateExpenseResponse>>
    {
        public UpdateExpenseDto? RequestParam { get; set; }
    }

    public class ApproveExpenseDto : IExpenseIdDto
    {
        public string? ExpenseId { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApproverComment { get; set; }
        public string? Action { get; set; }   // Approve, Reject
    }

    public class ApproveExpenseRequest : ExecutionRequest, IRequest<BaseResponse<ApproveExpenseResponse>>
    {
        public ApproveExpenseDto? RequestParam { get; set; }
    }

    public class ReimburseExpenseDto : IExpenseIdDto
    {
        public string? ExpenseId { get; set; }
        public decimal? ReimbursedAmount { get; set; }
        public string? PaymentMode { get; set; }
    }

    public class ReimburseExpenseRequest : ExecutionRequest, IRequest<BaseResponse<ReimburseExpenseResponse>>
    {
        public ReimburseExpenseDto? RequestParam { get; set; }
    }

    public class DeleteExpenseDto : IExpenseIdDto { public string? ExpenseId { get; set; } }

    public class DeleteExpenseRequest : ExecutionRequest, IRequest<BaseResponse<DeleteExpenseResponse>>
    {
        public DeleteExpenseDto? RequestParam { get; set; }
    }

    public class GetAllExpensesDto
    {
        public string? ExpenseId { get; set; }
        public string? EmployeeId { get; set; }
        public string? Status { get; set; }
        public string? Category { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetAllExpensesRequest : Request, IRequest<BaseResponsePagination<GetAllExpensesResponse>>
    {
        public GetAllExpensesDto? RequestParam { get; set; }
    }
}
