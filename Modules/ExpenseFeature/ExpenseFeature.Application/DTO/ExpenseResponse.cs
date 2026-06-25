using HRMS.Shared.Application.DTOs;

namespace ExpenseFeature.Application.DTO
{
    public class CreateExpenseResponse { public string? ExpenseId { get; set; } }
    public class UpdateExpenseResponse { public string? ExpenseId { get; set; } }
    public class ApproveExpenseResponse { public string? ExpenseId { get; set; } public string? Status { get; set; } }
    public class ReimburseExpenseResponse { public string? ExpenseId { get; set; } public string? Status { get; set; } }
    public class DeleteExpenseResponse { public string? ExpenseId { get; set; } }

    public class GetAllExpensesItem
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
        public string? Status { get; set; }
        public DateTime? SubmittedOn { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApproverComment { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public DateTime? ReimbursedOn { get; set; }
        public decimal? ReimbursedAmount { get; set; }
        public string? PaymentMode { get; set; }
        public string? ProjectCode { get; set; }
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllExpensesResponse
    {
        public List<GetAllExpensesItem>? Expenses { get; set; }
    }
}
