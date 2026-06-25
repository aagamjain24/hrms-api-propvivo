using HRMS.Shared.Application.DTOs;

namespace TrainingFeature.Application.DTO
{
    public class CreateTrainingResponse { public string? TrainingId { get; set; } }
    public class UpdateTrainingResponse { public string? TrainingId { get; set; } }
    public class CompleteTrainingResponse { public string? TrainingId { get; set; } public bool? Passed { get; set; } }
    public class UpdateTrainingStatusResponse { public string? TrainingId { get; set; } public string? Status { get; set; } }
    public class DeleteTrainingResponse { public string? TrainingId { get; set; } }

    public class GetAllTrainingsItem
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
        public string? Status { get; set; }
        public decimal? Score { get; set; }
        public decimal? PassingScore { get; set; }
        public string? CertificateUrl { get; set; }
        public DateTime? CompletedOn { get; set; }
        public string? Feedback { get; set; }
        public UserBaseItem? UserContext { get; set; }
    }

    public class GetAllTrainingsResponse
    {
        public List<GetAllTrainingsItem>? Trainings { get; set; }
    }
}
