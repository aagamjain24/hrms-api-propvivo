using FluentValidation;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.Extensions;

namespace ExpenseFeature.Application.DTO
{
    public class CreateExpenseValidator : AbstractValidator<CreateExpenseRequest>
    {
        public CreateExpenseValidator()
        {
            RuleFor(x => x.RequestParam).NotNull().WithMessage(string.Format(Messaging.IsRequired, "RequestParam"));
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.EmployeeId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));
                RuleFor(x => x.RequestParam!.Category).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "Category"));
                RuleFor(x => x.RequestParam!.Amount).GreaterThan(0).When(x => x.RequestParam!.Amount.HasValue).WithMessage("Amount must be greater than zero.");
                RuleFor(x => x.RequestParam!.ExpenseDate).NotNull().WithMessage(string.Format(Messaging.IsRequired, "ExpenseDate"));
            });
        }
    }

    public class UpdateExpenseValidator : AbstractValidator<UpdateExpenseRequest>
    {
        public UpdateExpenseValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.ExpenseId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "ExpenseId"));
                RuleFor(x => x.RequestParam!.EmployeeId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));
            });
        }
    }

    public class ApproveExpenseValidator : AbstractValidator<ApproveExpenseRequest>
    {
        public ApproveExpenseValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.ExpenseId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "ExpenseId"));
                RuleFor(x => x.RequestParam!.Action).NotEmpty().Must(a => a == "Approve" || a == "Reject").WithMessage("Action must be 'Approve' or 'Reject'.");
            });
        }
    }

    public class ReimburseExpenseValidator : AbstractValidator<ReimburseExpenseRequest>
    {
        public ReimburseExpenseValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.ExpenseId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "ExpenseId")));
        }
    }

    public class DeleteExpenseValidator : AbstractValidator<DeleteExpenseRequest>
    {
        public DeleteExpenseValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.ExpenseId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "ExpenseId")));
        }
    }
}
