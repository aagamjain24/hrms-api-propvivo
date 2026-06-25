using FluentValidation;
using HRMS.Shared.Application.Constants;

namespace RecruitmentFeature.Application.DTO
{
    public class CreateJobPostingValidator : AbstractValidator<CreateJobPostingRequest>
    {
        public CreateJobPostingValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.Title).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "Title"));
                RuleFor(x => x.RequestParam!.Department).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "Department"));
            });
        }
    }

    public class UpdateJobPostingValidator : AbstractValidator<UpdateJobPostingRequest>
    {
        public UpdateJobPostingValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.JobPostingId).NotEmpty());
        }
    }

    public class DeleteJobPostingValidator : AbstractValidator<DeleteJobPostingRequest>
    {
        public DeleteJobPostingValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.JobPostingId).NotEmpty());
        }
    }

    public class CreateJobApplicationValidator : AbstractValidator<CreateJobApplicationRequest>
    {
        public CreateJobApplicationValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.JobPostingId).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "JobPostingId"));
                RuleFor(x => x.RequestParam!.CandidateName).NotEmpty().WithMessage(string.Format(Messaging.IsRequired, "CandidateName"));
                RuleFor(x => x.RequestParam!.CandidateEmail).NotEmpty().EmailAddress().When(x => !string.IsNullOrEmpty(x.RequestParam!.CandidateEmail));
            });
        }
    }

    public class UpdateJobApplicationValidator : AbstractValidator<UpdateJobApplicationRequest>
    {
        public UpdateJobApplicationValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.ApplicationId).NotEmpty());
        }
    }

    public class AdvanceApplicationValidator : AbstractValidator<AdvanceApplicationRequest>
    {
        private static readonly string[] ValidStatuses = ["Applied", "Screening", "Interview", "Offer Extended", "Hired", "Rejected", "Withdrawn"];
        public AdvanceApplicationValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () =>
            {
                RuleFor(x => x.RequestParam!.ApplicationId).NotEmpty();
                RuleFor(x => x.RequestParam!.Status).Must(s => ValidStatuses.Contains(s)).WithMessage("Invalid application status.");
            });
        }
    }

    public class DeleteJobApplicationValidator : AbstractValidator<DeleteJobApplicationRequest>
    {
        public DeleteJobApplicationValidator()
        {
            RuleFor(x => x.RequestParam).NotNull();
            When(x => x.RequestParam != null, () => RuleFor(x => x.RequestParam!.ApplicationId).NotEmpty());
        }
    }
}
