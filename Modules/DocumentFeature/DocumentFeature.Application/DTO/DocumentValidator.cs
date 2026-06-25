using FluentValidation;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.Extensions;

namespace DocumentFeature.Application.DTO
{
    public class CreateDocumentValidator : AbstractValidator<CreateDocumentRequest>
    {
        public CreateDocumentValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new DocumentPayloadValidator<CreateDocumentDto>());
        }
    }

    public class UpdateDocumentValidator : AbstractValidator<UpdateDocumentRequest>
    {
        public UpdateDocumentValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new DocumentUpdatePayloadValidator());
        }
    }

    public class DeleteDocumentValidator : AbstractValidator<DeleteDocumentRequest>
    {
        public DeleteDocumentValidator()
        {
            this.ValidateRequiredRequestParam(
                x => x.RequestParam!,
                new DocumentIdValidator<DeleteDocumentDto>());
        }
    }

    internal class DocumentPayloadValidator<TDto> : AbstractValidator<TDto>
        where TDto : IDocumentPayloadDto
    {
        public DocumentPayloadValidator()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));

            RuleFor(x => x.DocName)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "DocName"));

            RuleFor(x => x.DocCategory)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "DocCategory"));
        }
    }

    internal class DocumentUpdatePayloadValidator : AbstractValidator<UpdateDocumentDto>
    {
        public DocumentUpdatePayloadValidator()
        {
            RuleFor(x => x.DocumentId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "DocumentId"));

            RuleFor(x => x.EmployeeId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "EmployeeId"));

            RuleFor(x => x.DocName)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "DocName"));
        }
    }

    internal class DocumentIdValidator<TDto> : AbstractValidator<TDto>
        where TDto : IDocumentIdDto
    {
        public DocumentIdValidator()
        {
            RuleFor(x => x.DocumentId)
                .NotEmpty()
                .WithMessage(string.Format(Messaging.IsRequired, "DocumentId"));
        }
    }
}
