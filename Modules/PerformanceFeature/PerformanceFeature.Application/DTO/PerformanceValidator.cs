using FluentValidation;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.Extensions;

namespace PerformanceFeature.Application.DTO
{
    public class CreateGoalValidator : AbstractValidator<CreateGoalRequest>
    {
        public CreateGoalValidator()
        {
            RuleFor(x => x.RequestParam).NotNull().WithMessage(string.Format(Messaging.IsRequired, "RequestParam"));
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.EmployeeId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));
                RuleFor(x => x.RequestParam!.Title).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "Title"));
            });
        }
    }

    public class UpdateGoalValidator : AbstractValidator<UpdateGoalRequest>
    {
        public UpdateGoalValidator()
        {
            RuleFor(x => x.RequestParam).NotNull().WithMessage(string.Format(Messaging.IsRequired, "RequestParam"));
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.GoalId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "GoalId"));
                RuleFor(x => x.RequestParam!.EmployeeId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));
                RuleFor(x => x.RequestParam!.CompletionPercentage).InclusiveBetween(0, 100).When(x => x.RequestParam!.CompletionPercentage.HasValue).WithMessage("CompletionPercentage must be between 0 and 100.");
            });
        }
    }

    public class DeleteGoalValidator : AbstractValidator<DeleteGoalRequest>
    {
        public DeleteGoalValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.GoalId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "GoalId")));
        }
    }

    public class CreateReviewValidator : AbstractValidator<CreateReviewRequest>
    {
        public CreateReviewValidator()
        {
            RuleFor(x => x.RequestParam).NotNull().WithMessage(string.Format(Messaging.IsRequired, "RequestParam"));
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.EmployeeId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));
                RuleFor(x => x.RequestParam!.ReviewType).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "ReviewType"));
                RuleFor(x => x.RequestParam!.OverallRating).InclusiveBetween(1, 5).When(x => x.RequestParam!.OverallRating.HasValue).WithMessage("OverallRating must be between 1 and 5.");
            });
        }
    }

    public class UpdateReviewValidator : AbstractValidator<UpdateReviewRequest>
    {
        public UpdateReviewValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.ReviewId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "ReviewId")));
        }
    }

    public class AcknowledgeReviewValidator : AbstractValidator<AcknowledgeReviewRequest>
    {
        public AcknowledgeReviewValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.ReviewId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "ReviewId")));
        }
    }

    public class DeleteReviewValidator : AbstractValidator<DeleteReviewRequest>
    {
        public DeleteReviewValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.ReviewId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "ReviewId")));
        }
    }
}
