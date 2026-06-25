using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using PerformanceFeature.Application.DTO;
using PerformanceFeature.Application.Repository;
using PerformanceFeature.Domain;

namespace PerformanceFeature.Infrastructure
{
    public class GoalEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PerformanceGoal>(entity =>
            {
                entity.ToTable("PerformanceGoal");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Category).HasMaxLength(50);
                entity.Property(e => e.Priority).HasMaxLength(20);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.ReviewCycle).HasMaxLength(20);
                entity.Property(e => e.CompletionPercentage).HasColumnType("decimal(5,2)");
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.EmployeeId);
                entity.HasIndex(e => e.Status);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    public class ReviewEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PerformanceReview>(entity =>
            {
                entity.ToTable("PerformanceReview");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.ReviewType).HasMaxLength(50);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.OverallRating).HasColumnType("decimal(3,1)");
                entity.Property(e => e.PerformanceScore).HasColumnType("decimal(5,2)");
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.EmployeeId);
                entity.HasIndex(e => e.Status);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    public class GoalRepository : PostgresDbRepository<PerformanceGoal>, IGoalRepository
    {
        public GoalRepository(PostgresDbContext context, ILogger<GoalRepository> logger, ITelemetryService telemetryService, IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor) { }

        public override string TableName { get; } = nameof(PerformanceGoal);
        public override string GenerateId(PerformanceGoal entity) => Guid.NewGuid().ToString();

        private Expression<Func<PerformanceGoal, bool>> BuildQuery(GetAllGoalsRequest request)
        {
            Expression<Func<PerformanceGoal, bool>> filter = x => x.DocumentType == nameof(PerformanceGoal);
            if (request.RequestParam == null) return filter;
            var req = request.RequestParam;
            if (!string.IsNullOrEmpty(req.GoalId)) filter = filter.And(x => x.Id == req.GoalId);
            if (!string.IsNullOrEmpty(req.EmployeeId)) filter = filter.And(x => x.EmployeeId == req.EmployeeId);
            if (!string.IsNullOrEmpty(req.Status)) filter = filter.And(x => x.Status == req.Status);
            if (!string.IsNullOrEmpty(req.Priority)) filter = filter.And(x => x.Priority == req.Priority);
            if (!string.IsNullOrEmpty(req.ReviewCycle)) filter = filter.And(x => x.ReviewCycle == req.ReviewCycle);
            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var kw = req.Keyword.ToLower().Trim();
                Expression<Func<PerformanceGoal, bool>> kwf = n => false;
                kwf = kwf.Or(a => a.Title != null && a.Title.ToLower().Contains(kw))
                         .Or(a => a.EmployeeName != null && a.EmployeeName.ToLower().Contains(kw))
                         .Or(a => a.Description != null && a.Description.ToLower().Contains(kw));
                filter = filter.And(kwf);
            }
            return filter;
        }

        public async Task<(IEnumerable<PerformanceGoal> result, int count)> GetAllGoalsWithCountAsync(GetAllGoalsRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.DueDate;
            return await GetItemsWithCountAsync(BuildQuery(request), request, orderBy);
        }

        public async Task<PerformanceGoal?> GetGoalAsync(GetAllGoalsRequest request)
            => await GetItemAsync(BuildQuery(request));
    }

    public class ReviewRepository : PostgresDbRepository<PerformanceReview>, IReviewRepository
    {
        public ReviewRepository(PostgresDbContext context, ILogger<ReviewRepository> logger, ITelemetryService telemetryService, IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor) { }

        public override string TableName { get; } = nameof(PerformanceReview);
        public override string GenerateId(PerformanceReview entity) => Guid.NewGuid().ToString();

        private Expression<Func<PerformanceReview, bool>> BuildQuery(GetAllReviewsRequest request)
        {
            Expression<Func<PerformanceReview, bool>> filter = x => x.DocumentType == nameof(PerformanceReview);
            if (request.RequestParam == null) return filter;
            var req = request.RequestParam;
            if (!string.IsNullOrEmpty(req.ReviewId)) filter = filter.And(x => x.Id == req.ReviewId);
            if (!string.IsNullOrEmpty(req.EmployeeId)) filter = filter.And(x => x.EmployeeId == req.EmployeeId);
            if (!string.IsNullOrEmpty(req.Status)) filter = filter.And(x => x.Status == req.Status);
            if (!string.IsNullOrEmpty(req.ReviewType)) filter = filter.And(x => x.ReviewType == req.ReviewType);
            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var kw = req.Keyword.ToLower().Trim();
                Expression<Func<PerformanceReview, bool>> kwf = n => false;
                kwf = kwf.Or(a => a.EmployeeName != null && a.EmployeeName.ToLower().Contains(kw))
                         .Or(a => a.ReviewerName != null && a.ReviewerName.ToLower().Contains(kw))
                         .Or(a => a.Comments != null && a.Comments.ToLower().Contains(kw));
                filter = filter.And(kwf);
            }
            return filter;
        }

        public async Task<(IEnumerable<PerformanceReview> result, int count)> GetAllReviewsWithCountAsync(GetAllReviewsRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.ReviewPeriodStart;
            return await GetItemsWithCountAsync(BuildQuery(request), request, orderBy);
        }

        public async Task<PerformanceReview?> GetReviewAsync(GetAllReviewsRequest request)
            => await GetItemAsync(BuildQuery(request));
    }
}
