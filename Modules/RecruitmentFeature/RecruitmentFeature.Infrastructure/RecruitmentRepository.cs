using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using RecruitmentFeature.Application.DTO;
using RecruitmentFeature.Application.Repository;
using RecruitmentFeature.Domain;

namespace RecruitmentFeature.Infrastructure
{
    // ── Entity Configurators ──────────────────────────────────────────────────────

    public class JobPostingEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JobPosting>(entity =>
            {
                entity.ToTable("JobPosting");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.EmploymentType).HasMaxLength(50);
                entity.Property(e => e.Currency).HasMaxLength(10);
                entity.Property(e => e.SalaryMin).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SalaryMax).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.Department);
                entity.HasIndex(e => e.PostedOn);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    public class JobApplicationEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JobApplication>(entity =>
            {
                entity.ToTable("JobApplication");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Source).HasMaxLength(100);
                entity.Property(e => e.OfferedSalary).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.JobPostingId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.AppliedOn);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    // ── Repositories ──────────────────────────────────────────────────────────────

    public class JobPostingRepository : PostgresDbRepository<JobPosting>, IJobPostingRepository
    {
        public JobPostingRepository(PostgresDbContext context, ILogger<JobPostingRepository> logger, ITelemetryService telemetryService, IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor) { }

        public override string TableName { get; } = nameof(JobPosting);
        public override string GenerateId(JobPosting entity) => Guid.NewGuid().ToString();

        private Expression<Func<JobPosting, bool>> BuildQuery(GetAllJobPostingsRequest request)
        {
            Expression<Func<JobPosting, bool>> filter = x => x.DocumentType == nameof(JobPosting);
            if (request.RequestParam == null) return filter;
            var req = request.RequestParam;
            if (!string.IsNullOrEmpty(req.JobPostingId)) filter = filter.And(x => x.Id == req.JobPostingId);
            if (!string.IsNullOrEmpty(req.Status)) filter = filter.And(x => x.Status == req.Status);
            if (!string.IsNullOrEmpty(req.Department)) filter = filter.And(x => x.Department == req.Department);
            if (!string.IsNullOrEmpty(req.EmploymentType)) filter = filter.And(x => x.EmploymentType == req.EmploymentType);
            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var kw = req.Keyword.ToLower().Trim();
                Expression<Func<JobPosting, bool>> kwFilter = n => false;
                kwFilter = kwFilter
                    .Or(x => x.Title != null && x.Title.ToLower().Contains(kw))
                    .Or(x => x.Department != null && x.Department.ToLower().Contains(kw))
                    .Or(x => x.Location != null && x.Location.ToLower().Contains(kw));
                filter = filter.And(kwFilter);
            }
            return filter;
        }

        public async Task<(IEnumerable<JobPosting> result, int count)> GetAllJobPostingsWithCountAsync(GetAllJobPostingsRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CreatedOn;
            return await GetItemsWithCountAsync(BuildQuery(request), request, orderBy);
        }

        public async Task<JobPosting?> GetJobPostingAsync(GetAllJobPostingsRequest request)
            => await GetItemAsync(BuildQuery(request));
    }

    public class JobApplicationRepository : PostgresDbRepository<JobApplication>, IJobApplicationRepository
    {
        public JobApplicationRepository(PostgresDbContext context, ILogger<JobApplicationRepository> logger, ITelemetryService telemetryService, IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor) { }

        public override string TableName { get; } = nameof(JobApplication);
        public override string GenerateId(JobApplication entity) => Guid.NewGuid().ToString();

        private Expression<Func<JobApplication, bool>> BuildQuery(GetAllJobApplicationsRequest request)
        {
            Expression<Func<JobApplication, bool>> filter = x => x.DocumentType == nameof(JobApplication);
            if (request.RequestParam == null) return filter;
            var req = request.RequestParam;
            if (!string.IsNullOrEmpty(req.ApplicationId)) filter = filter.And(x => x.Id == req.ApplicationId);
            if (!string.IsNullOrEmpty(req.JobPostingId)) filter = filter.And(x => x.JobPostingId == req.JobPostingId);
            if (!string.IsNullOrEmpty(req.Status)) filter = filter.And(x => x.Status == req.Status);
            if (!string.IsNullOrEmpty(req.Source)) filter = filter.And(x => x.Source == req.Source);
            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var kw = req.Keyword.ToLower().Trim();
                Expression<Func<JobApplication, bool>> kwFilter = n => false;
                kwFilter = kwFilter
                    .Or(x => x.CandidateName != null && x.CandidateName.ToLower().Contains(kw))
                    .Or(x => x.CandidateEmail != null && x.CandidateEmail.ToLower().Contains(kw))
                    .Or(x => x.JobPostingTitle != null && x.JobPostingTitle.ToLower().Contains(kw));
                filter = filter.And(kwFilter);
            }
            return filter;
        }

        public async Task<(IEnumerable<JobApplication> result, int count)> GetAllJobApplicationsWithCountAsync(GetAllJobApplicationsRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CreatedOn;
            return await GetItemsWithCountAsync(BuildQuery(request), request, orderBy);
        }

        public async Task<JobApplication?> GetJobApplicationAsync(GetAllJobApplicationsRequest request)
            => await GetItemAsync(BuildQuery(request));
    }
}
