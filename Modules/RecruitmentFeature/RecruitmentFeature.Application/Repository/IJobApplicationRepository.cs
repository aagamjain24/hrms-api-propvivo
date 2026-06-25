using HRMS.Core.Postgres.Repositories;
using RecruitmentFeature.Application.DTO;
using RecruitmentFeature.Domain;

namespace RecruitmentFeature.Application.Repository
{
    public interface IJobApplicationRepository : IPostgresRepository<JobApplication>
    {
        Task<(IEnumerable<JobApplication> result, int count)> GetAllJobApplicationsWithCountAsync(GetAllJobApplicationsRequest request);
        Task<JobApplication?> GetJobApplicationAsync(GetAllJobApplicationsRequest request);
    }
}
