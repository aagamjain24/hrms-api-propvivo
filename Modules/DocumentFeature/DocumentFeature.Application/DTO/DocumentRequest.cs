using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace DocumentFeature.Application.DTO
{
    public interface IDocumentIdDto
    {
        string? DocumentId { get; set; }
    }

    public interface IDocumentPayloadDto
    {
        string? EmployeeId { get; set; }
        string? EmployeeName { get; set; }
        string? DocName { get; set; }
        string? DocCategory { get; set; }
        string? FileUrl { get; set; }
        long? FileSizeBytes { get; set; }
        string? FileExtension { get; set; }
        string? UploadedBy { get; set; }
        DateTime? ExpiryDate { get; set; }
        string? Description { get; set; }
    }

    public class CreateDocumentDto : IDocumentPayloadDto
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? DocName { get; set; }
        public string? DocCategory { get; set; }
        public string? FileUrl { get; set; }
        public long? FileSizeBytes { get; set; }
        public string? FileExtension { get; set; }
        public string? UploadedBy { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Description { get; set; }
    }

    public class CreateDocumentRequest : ExecutionRequest, IRequest<BaseResponse<CreateDocumentResponse>>
    {
        public CreateDocumentDto? RequestParam { get; set; }
    }

    public class UpdateDocumentDto : IDocumentIdDto, IDocumentPayloadDto
    {
        public string? DocumentId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? DocName { get; set; }
        public string? DocCategory { get; set; }
        public string? FileUrl { get; set; }
        public long? FileSizeBytes { get; set; }
        public string? FileExtension { get; set; }
        public string? UploadedBy { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
    }

    public class UpdateDocumentRequest : ExecutionRequest, IRequest<BaseResponse<UpdateDocumentResponse>>
    {
        public UpdateDocumentDto? RequestParam { get; set; }
    }

    public class DeleteDocumentDto : IDocumentIdDto
    {
        public string? DocumentId { get; set; }
    }

    public class DeleteDocumentRequest : ExecutionRequest, IRequest<BaseResponse<DeleteDocumentResponse>>
    {
        public DeleteDocumentDto? RequestParam { get; set; }
    }

    public class GetAllDocumentsDto
    {
        public string? DocumentId { get; set; }
        public string? EmployeeId { get; set; }
        public string? DocCategory { get; set; }
        public string? Status { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetAllDocumentsRequest : Request, IRequest<BaseResponsePagination<GetAllDocumentsResponse>>
    {
        public GetAllDocumentsDto? RequestParam { get; set; }
    }
}
