using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace PayrollFeature.Application.DTO
{
    public interface IPayrollIdDto
    {
        string? PayrollId { get; set; }
    }

    public interface IPayrollPayloadDto
    {
        string? EmployeeId { get; set; }
        string? EmployeeName { get; set; }
        DateTime? PayPeriodStart { get; set; }
        DateTime? PayPeriodEnd { get; set; }
        decimal? BasicSalary { get; set; }
        decimal? HouseRentAllowance { get; set; }
        decimal? TransportAllowance { get; set; }
        decimal? MedicalAllowance { get; set; }
        decimal? OtherAllowances { get; set; }
        decimal? GrossEarnings { get; set; }
        decimal? ProvidentFund { get; set; }
        decimal? ProfessionalTax { get; set; }
        decimal? IncomeTax { get; set; }
        decimal? OtherDeductions { get; set; }
        decimal? TotalDeductions { get; set; }
        decimal? NetPay { get; set; }
        string? PaymentMode { get; set; }
        string? BankAccountNumber { get; set; }
        string? Remarks { get; set; }
    }

    public class CreatePayrollDto : IPayrollPayloadDto
    {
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
        public string? PaymentMode { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? Remarks { get; set; }
    }

    public class CreatePayrollRequest : ExecutionRequest, IRequest<BaseResponse<CreatePayrollResponse>>
    {
        public CreatePayrollDto? RequestParam { get; set; }
    }

    public class UpdatePayrollDto : IPayrollIdDto, IPayrollPayloadDto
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
        public string? PaymentMode { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? Remarks { get; set; }
        public string? PaymentStatus { get; set; }
    }

    public class UpdatePayrollRequest : ExecutionRequest, IRequest<BaseResponse<UpdatePayrollResponse>>
    {
        public UpdatePayrollDto? RequestParam { get; set; }
    }

    public class ProcessPayrollDto : IPayrollIdDto
    {
        public string? PayrollId { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? PaymentMode { get; set; }
    }

    public class ProcessPayrollRequest : ExecutionRequest, IRequest<BaseResponse<ProcessPayrollResponse>>
    {
        public ProcessPayrollDto? RequestParam { get; set; }
    }

    public class DeletePayrollDto : IPayrollIdDto
    {
        public string? PayrollId { get; set; }
    }

    public class DeletePayrollRequest : ExecutionRequest, IRequest<BaseResponse<DeletePayrollResponse>>
    {
        public DeletePayrollDto? RequestParam { get; set; }
    }

    public class GetAllPayrollsDto
    {
        public string? PayrollId { get; set; }
        public string? EmployeeId { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetAllPayrollsRequest : Request, IRequest<BaseResponsePagination<GetAllPayrollsResponse>>
    {
        public GetAllPayrollsDto? RequestParam { get; set; }
    }
}
