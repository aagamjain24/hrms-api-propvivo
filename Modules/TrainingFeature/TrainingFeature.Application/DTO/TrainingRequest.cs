using HRMS.Core.Postgres.Common;
using HRMS.Shared.Application.DTOs;
using MediatR;

namespace TrainingFeature.Application.DTO
{
    public interface ITrainingIdDto { string? TrainingId { get; set; } }

    public interface ITrainingPayloadDto
    {
        string? EmployeeId { get; set; }
        string? EmployeeName { get; set; }
        string? ProgramTitle { get; set; }
        string? Category { get; set; }
        string? TrainerName { get; set; }
        string? TrainerType { get; set; }
        string? Mode { get; set; }
        string? Venue { get; set; }
        DateTime? StartDate { get; set; }
        DateTime? EndDate { get; set; }
        decimal? DurationHours { get; set; }
        decimal? PassingScore { get; set; }
    }

    public class CreateTrainingDto : ITrainingPayloadDto
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ProgramTitle { get; set; }
        public string? Category { get; set; }
        public string? TrainerName { get; set; }
        public string? TrainerType { get; set; }
        public string? Mode { get; set; }
        public string? Venue { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? DurationHours { get; set; }
        public decimal? PassingScore { get; set; }
    }

    public class CreateTrainingRequest : ExecutionRequest, IRequest<BaseResponse<CreateTrainingResponse>>
    {
        public CreateTrainingDto? RequestParam { get; set; }
    }

    public class UpdateTrainingDto : ITrainingIdDto, ITrainingPayloadDto
    {
        public string? TrainingId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? ProgramTitle { get; set; }
        public string? Category { get; set; }
        public string? TrainerName { get; set; }
        public string? TrainerType { get; set; }
        public string? Mode { get; set; }
        public string? Venue { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? DurationHours { get; set; }
        public decimal? PassingScore { get; set; }
    }

    public class UpdateTrainingRequest : ExecutionRequest, IRequest<BaseResponse<UpdateTrainingResponse>>
    {
        public UpdateTrainingDto? RequestParam { get; set; }
    }

    public class CompleteTrainingDto : ITrainingIdDto
    {
        public string? TrainingId { get; set; }
        public decimal? Score { get; set; }
        public string? CertificateUrl { get; set; }
        public string? Feedback { get; set; }
        public DateTime? CompletedOn { get; set; }
    }

    public class CompleteTrainingRequest : ExecutionRequest, IRequest<BaseResponse<CompleteTrainingResponse>>
    {
        public CompleteTrainingDto? RequestParam { get; set; }
    }

    public class UpdateTrainingStatusDto : ITrainingIdDto
    {
        public string? TrainingId { get; set; }
        public string? Status { get; set; }  // Enrolled, Ongoing, Dropped, Cancelled
    }

    public class UpdateTrainingStatusRequest : ExecutionRequest, IRequest<BaseResponse<UpdateTrainingStatusResponse>>
    {
        public UpdateTrainingStatusDto? RequestParam { get; set; }
    }

    public class DeleteTrainingDto : ITrainingIdDto { public string? TrainingId { get; set; } }

    public class DeleteTrainingRequest : ExecutionRequest, IRequest<BaseResponse<DeleteTrainingResponse>>
    {
        public DeleteTrainingDto? RequestParam { get; set; }
    }

    public class GetAllTrainingsDto
    {
        public string? TrainingId { get; set; }
        public string? EmployeeId { get; set; }
        public string? Status { get; set; }
        public string? Category { get; set; }
        public string? Mode { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetAllTrainingsRequest : Request, IRequest<BaseResponsePagination<GetAllTrainingsResponse>>
    {
        public GetAllTrainingsDto? RequestParam { get; set; }
    }
}
