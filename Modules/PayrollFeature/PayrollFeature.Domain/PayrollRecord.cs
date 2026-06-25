using HRMS.Core.Postgres.Common;
using HRMS.Shared.Domain.Entity;

namespace PayrollFeature.Domain
{
    public class PayrollRecord : BaseEntity
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? PayPeriodStart { get; set; }
        public DateTime? PayPeriodEnd { get; set; }
        // Earnings
        public decimal? BasicSalary { get; set; }
        public decimal? HouseRentAllowance { get; set; }
        public decimal? TransportAllowance { get; set; }
        public decimal? MedicalAllowance { get; set; }
        public decimal? OtherAllowances { get; set; }
        public decimal? GrossEarnings { get; set; }
        // Deductions
        public decimal? ProvidentFund { get; set; }
        public decimal? ProfessionalTax { get; set; }
        public decimal? IncomeTax { get; set; }
        public decimal? OtherDeductions { get; set; }
        public decimal? TotalDeductions { get; set; }
        // Net
        public decimal? NetPay { get; set; }
        // Payment
        public string? PaymentStatus { get; set; }  // Pending, Processed, Failed, Cancelled
        public DateTime? PaymentDate { get; set; }
        public string? PaymentMode { get; set; }    // Bank Transfer, Cash, Cheque
        public string? BankAccountNumber { get; set; }
        public string? Remarks { get; set; }
        public UserBase? UserContext { get; set; }
    }
}
