using HRMS.Core.Postgres.Repositories;
using PerformanceFeature.Application.DTO;
using PerformanceFeature.Domain;

namespace PerformanceFeature.Application.Repository
{
    public interface IReviewRepository : IPostgresRepository<PerformanceReview>
    {
        Task<(IEnumerable<PerformanceReview> result, int count)> GetAllReviewsWithCountAsync(GetAllReviewsRequest request);
        Task<PerformanceReview?> GetReviewAsync(GetAllReviewsRequest request);
    }
}
