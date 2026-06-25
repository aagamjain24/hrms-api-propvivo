using HRMS.Core.Postgres.Repositories;
using TrainingFeature.Application.DTO;
using TrainingFeature.Domain;

namespace TrainingFeature.Application.Repository
{
    public interface ITrainingRepository : IPostgresRepository<TrainingRecord>
    {
        Task<(IEnumerable<TrainingRecord> result, int count)> GetAllTrainingsWithCountAsync(GetAllTrainingsRequest request);
        Task<TrainingRecord?> GetTrainingAsync(GetAllTrainingsRequest request);
    }
}
