using HRMS.Core.Postgres.Repositories;
using RecruitmentFeature.Application.DTO;
using RecruitmentFeature.Domain;

namespace RecruitmentFeature.Application.Repository
{
    public interface IJobPostingRepository : IPostgresRepository<JobPosting>
    {
        Task<(IEnumerable<JobPosting> result, int count)> GetAllJobPostingsWithCountAsync(GetAllJobPostingsRequest request);
        Task<JobPosting?> GetJobPostingAsync(GetAllJobPostingsRequest request);
    }
}
