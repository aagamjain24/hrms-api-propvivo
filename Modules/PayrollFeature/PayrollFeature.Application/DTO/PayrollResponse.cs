using HRMS.Shared.Application.DTOs;

namespace PayrollFeature.Application.DTO
{
    public class CreatePayrollResponse { public string? PayrollId { get; set; } }
    public class UpdatePayrollResponse { public string? PayrollId { get; set; } }
    public class ProcessPayrollResponse { public string? PayrollId { get; set; } public string? PaymentStatus { get; set; } }
    public class DeletePayrollResponse { public string? PayrollId { get; set; } }

    public class GetAllPayrollsItem
    {
        public string? PayrollId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? PayPeriodStart { get; set; }
        public DateTime? PayPeriodEnd { get; set; }
        public decimal? BasicSalary { get; set; }
        public decimal? HouseRentAllowance { get; set; }
        public decimal? TransportAllowance { get; set; }
        public decimal? MedicalAllowance { get; set; }
        public decimal? OtherAllowances { get; set; }
        public decimal? GrossEarnings { get; set; }
        public decimal? ProvidentFund { get; set; }
        public decimal? ProfessionalTax { get; set; }
        public decimal? IncomeTax { get; set; }
        public decimal? OtherDeductions { get; set; }
        public decimal? TotalDeductions { get; set; }
        public decimal? NetPay { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? PaymentMode { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? Remarks { get; set; }
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllPayrollsResponse
    {
        public List<GetAllPayrollsItem>? PayrollRecords { get; set; }
    }
}
