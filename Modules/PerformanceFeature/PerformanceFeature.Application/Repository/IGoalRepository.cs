using HRMS.Core.Postgres.Repositories;
using PerformanceFeature.Application.DTO;
using PerformanceFeature.Domain;

namespace PerformanceFeature.Application.Repository
{
    public interface IGoalRepository : IPostgresRepository<PerformanceGoal>
    {
        Task<(IEnumerable<PerformanceGoal> result, int count)> GetAllGoalsWithCountAsync(GetAllGoalsRequest request);
        Task<PerformanceGoal?> GetGoalAsync(GetAllGoalsRequest request);
    }
}
