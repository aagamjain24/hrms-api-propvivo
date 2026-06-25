using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace ExpenseFeature.Domain
{
    public class ExpenseClaim : BaseEntity
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? ExpenseDate { get; set; }
        public string? Category { get; set; }        // Travel, Meals, Accommodation, Office Supplies, Training, Medical, Other
        public string? Description { get; set; }
        public decimal? Amount { get; set; }
        public string? Currency { get; set; }        // INR, USD, EUR etc.
        public string? ReceiptUrl { get; set; }
        public string? Status { get; set; }          // Pending, Approved, Rejected, Reimbursed
        public DateTime? SubmittedOn { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApproverComment { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public DateTime? ReimbursedOn { get; set; }
        public decimal? ReimbursedAmount { get; set; }
        public string? PaymentMode { get; set; }     // Bank Transfer, Cash
        public string? ProjectCode { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
