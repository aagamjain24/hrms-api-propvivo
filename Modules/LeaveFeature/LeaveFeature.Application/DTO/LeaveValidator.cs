using FluentValidation;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.Extensions;

namespace LeaveFeature.Application.DTO
{
    public class CreateLeaveValidator : AbstractValidator<CreateLeaveRequest>
    {
        public CreateLeaveValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new LeavePayloadValidator<CreateLeaveRequestDto>());
        }
    }

    public class UpdateLeaveValidator : AbstractValidator<UpdateLeaveRequest>
    {
        public UpdateLeaveValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new LeaveUpdatePayloadValidator());
        }
    }

    public class ApproveLeaveValidator : AbstractValidator<ApproveLeaveRequest>
    {
        public ApproveLeaveValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new ApproveLeavePayloadValidator());
        }
    }

    public class DeleteLeaveValidator : AbstractValidator<DeleteLeaveRequest>
    {
        public DeleteLeaveValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new LeaveIdValidator<DeleteLeaveDto>());
        }
    }

    internal class LeavePayloadValidator<TDto> : AbstractValidator<TDto>
        where TDto : ILeavePayloadDto
    {
        public LeavePayloadValidator()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));

            RuleFor(x => x.LeaveType)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "LeaveType"));

            RuleFor(x => x.FromDate)
                .NotNull()
                .WithMessage(string.Format(Messaging.IsRequired, "FromDate"));

            RuleFor(x => x.ToDate)
                .NotNull()
                .WithMessage(string.Format(Messaging.IsRequired, "ToDate"));
        }
    }

    internal class LeaveUpdatePayloadValidator : AbstractValidator<UpdateLeaveRequestDto>
    {
        public LeaveUpdatePayloadValidator()
        {
            RuleFor(x => x.LeaveRequestId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "LeaveRequestId"));

            RuleFor(x => x.EmployeeId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));

            RuleFor(x => x.LeaveType)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "LeaveType"));
        }
    }

    internal class ApproveLeavePayloadValidator : AbstractValidator<ApproveLeaveDto>
    {
        public ApproveLeavePayloadValidator()
        {
            RuleFor(x => x.LeaveRequestId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "LeaveRequestId"));

            RuleFor(x => x.Action)
                .NotEmpty()
                .Must(a => a == "Approve" || a == "Reject")
                .WithMessage("Action must be 'Approve' or 'Reject'.");
        }
    }

    internal class LeaveIdValidator<TDto> : AbstractValidator<TDto>
        where TDto : ILeaveIdDto
    {
        public LeaveIdValidator()
        {
            RuleFor(x => x.LeaveRequestId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "LeaveRequestId"));
        }
    }
}
