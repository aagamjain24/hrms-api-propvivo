using FluentValidation;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.Extensions;

namespace PayrollFeature.Application.DTO
{
    public class CreatePayrollValidator : AbstractValidator<CreatePayrollRequest>
    {
        public CreatePayrollValidator()
        {
            this.ValidateRequiredRequestParam(x => x.RequestParam!, new PayrollPayloadValidator<CreatePayrollDto>());
        }
    }

    public class UpdatePayrollValidator : AbstractValidator<UpdatePayrollRequest>
    {
        public UpdatePayrollValidator()
        {
            this.ValidateRequiredRequestParam(x => x.RequestParam!, new PayrollUpdatePayloadValidator());
        }
    }

    public class ProcessPayrollValidator : AbstractValidator<ProcessPayrollRequest>
    {
        public ProcessPayrollValidator()
        {
            this.ValidateRequiredRequestParam(x => x.RequestParam!, new PayrollIdValidator<ProcessPayrollDto>());
        }
    }

    public class DeletePayrollValidator : AbstractValidator<DeletePayrollRequest>
    {
        public DeletePayrollValidator()
        {
            this.ValidateRequiredRequestParam(x => x.RequestParam!, new PayrollIdValidator<DeletePayrollDto>());
        }
    }

    internal class PayrollPayloadValidator<TDto> : AbstractValidator<TDto>
        where TDto : IPayrollPayloadDto
    {
        public PayrollPayloadValidator()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));

            RuleFor(x => x.PayPeriodStart)
                .NotNull()
                .WithMessage(string.Format(Messaging.IsRequired, "PayPeriodStart"));

            RuleFor(x => x.PayPeriodEnd)
                .NotNull()
                .WithMessage(string.Format(Messaging.IsRequired, "PayPeriodEnd"));

            RuleFor(x => x.BasicSalary)
                .GreaterThanOrEqualTo(0)
                .When(x => x.BasicSalary.HasValue)
                .WithMessage("BasicSalary must be non-negative.");
        }
    }

    internal class PayrollUpdatePayloadValidator : AbstractValidator<UpdatePayrollDto>
    {
        public PayrollUpdatePayloadValidator()
        {
            RuleFor(x => x.PayrollId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "PayrollId"));

            RuleFor(x => x.EmployeeId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));
        }
    }

    internal class PayrollIdValidator<TDto> : AbstractValidator<TDto>
        where TDto : IPayrollIdDto
    {
        public PayrollIdValidator()
        {
            RuleFor(x => x.PayrollId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "PayrollId"));
        }
    }
}
