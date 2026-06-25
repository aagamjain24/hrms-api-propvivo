using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using TrainingFeature.Application.DTO;
using TrainingFeature.Application.Repository;
using TrainingFeature.Domain;

namespace TrainingFeature.Infrastructure
{
    public class TrainingEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TrainingRecord>(entity =>
            {
                entity.ToTable("TrainingRecord");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Mode).HasMaxLength(50);
                entity.Property(e => e.TrainerType).HasMaxLength(50);
                entity.Property(e => e.DurationHours).HasColumnType("decimal(6,2)");
                entity.Property(e => e.Score).HasColumnType("decimal(5,2)");
                entity.Property(e => e.PassingScore).HasColumnType("decimal(5,2)");
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.EmployeeId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.StartDate);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    public class TrainingRepository : PostgresDbRepository<TrainingRecord>, ITrainingRepository
    {
        public TrainingRepository(
            PostgresDbContext context,
            ILogger<TrainingRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(TrainingRecord);

        public override string GenerateId(TrainingRecord entity) => Guid.NewGuid().ToString();

        private Expression<Func<TrainingRecord, bool>> BuildQuery(GetAllTrainingsRequest request)
        {
            Expression<Func<TrainingRecord, bool>> filter = x => x.DocumentType == nameof(TrainingRecord);

            if (request.RequestParam == null)
                return filter;

            var req = request.RequestParam;

            if (!string.IsNullOrEmpty(req.TrainingId))
                filter = filter.And(x => x.Id == req.TrainingId);

            if (!string.IsNullOrEmpty(req.EmployeeId))
                filter = filter.And(x => x.EmployeeId == req.EmployeeId);

            if (!string.IsNullOrEmpty(req.Status))
                filter = filter.And(x => x.Status == req.Status);

            if (!string.IsNullOrEmpty(req.Category))
                filter = filter.And(x => x.Category == req.Category);

            if (!string.IsNullOrEmpty(req.Mode))
                filter = filter.And(x => x.Mode == req.Mode);

            if (req.FromDate.HasValue)
                filter = filter.And(x => x.StartDate >= req.FromDate.Value);

            if (req.ToDate.HasValue)
                filter = filter.And(x => x.StartDate <= req.ToDate.Value);

            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var keyword = req.Keyword.ToLower().Trim();
                Expression<Func<TrainingRecord, bool>> kw = n => false;
                kw = kw
                    .Or(a => a.ProgramTitle != null && a.ProgramTitle.ToLower().Contains(keyword))
                    .Or(a => a.EmployeeName != null && a.EmployeeName.ToLower().Contains(keyword))
                    .Or(a => a.TrainerName != null && a.TrainerName.ToLower().Contains(keyword));
                filter = filter.And(kw);
            }

            return filter;
        }

        public async Task<(IEnumerable<TrainingRecord> result, int count)> GetAllTrainingsWithCountAsync(GetAllTrainingsRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CreatedOn;
            return await GetItemsWithCountAsync(BuildQuery(request), request, orderBy);
        }

        public async Task<TrainingRecord?> GetTrainingAsync(GetAllTrainingsRequest request)
        {
            return await GetItemAsync(BuildQuery(request));
        }
    }
}
