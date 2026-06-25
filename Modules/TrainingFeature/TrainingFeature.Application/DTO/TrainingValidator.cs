using FluentValidation;
using HRMS.Shared.Application.Constants;

namespace TrainingFeature.Application.DTO
{
    public class CreateTrainingValidator : AbstractValidator<CreateTrainingRequest>
    {
        public CreateTrainingValidator()
        {
            RuleFor(x => x.RequestParam).NotNull().WithMessage(string.Format(Messaging.IsRequired, "RequestParam"));
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.EmployeeId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));
                RuleFor(x => x.RequestParam!.ProgramTitle).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "ProgramTitle"));
                RuleFor(x => x.RequestParam!.Category).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "Category"));
            });
        }
    }

    public class UpdateTrainingValidator : AbstractValidator<UpdateTrainingRequest>
    {
        public UpdateTrainingValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.TrainingId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "TrainingId"));
                RuleFor(x => x.RequestParam!.EmployeeId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));
            });
        }
    }

    public class CompleteTrainingValidator : AbstractValidator<CompleteTrainingRequest>
    {
        public CompleteTrainingValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.TrainingId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "TrainingId"));
                RuleFor(x => x.RequestParam!.Score)
                    .InclusiveBetween(0, 100).When(x => x.RequestParam!.Score.HasValue)
                    .WithMessage("Score must be between 0 and 100.");
            });
        }
    }

    public class UpdateTrainingStatusValidator : AbstractValidator<UpdateTrainingStatusRequest>
    {
        private static readonly string[] ValidStatuses = ["Enrolled", "Ongoing", "Dropped", "Cancelled", "Planned"];
        public UpdateTrainingStatusValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.TrainingId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "TrainingId"));
                RuleFor(x => x.RequestParam!.Status).Must(s => ValidStatuses.Contains(s)).WithMessage("Invalid status value.");
            });
        }
    }

    public class DeleteTrainingValidator : AbstractValidator<DeleteTrainingRequest>
    {
        public DeleteTrainingValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.TrainingId).NotEmpty());
        }
    }
}
