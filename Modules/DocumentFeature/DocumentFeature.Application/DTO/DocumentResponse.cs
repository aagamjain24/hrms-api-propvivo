using HRMS.Shared.Application.DTOs;

namespace DocumentFeature.Application.DTO
{
    public class CreateDocumentResponse
    {
        public string? DocumentId { get; set; }
    }

    public class UpdateDocumentResponse
    {
        public string? DocumentId { get; set; }
    }

    public class DeleteDocumentResponse
    {
        public string? DocumentId { get; set; }
    }

    public class GetAllDocumentsItem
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
        public DateTime? UploadedOn { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; }
        public string? Description { get; set; }
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllDocumentsResponse
    {
        public List<GetAllDocumentsItem>? Documents { get; set; }
    }
}
