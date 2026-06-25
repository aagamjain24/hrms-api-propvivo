using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using LeaveFeature.Application.DTO;
using LeaveFeature.Application.Repository;
using LeaveFeature.Domain;

namespace LeaveFeature.Infrastructure
{
    public class LeaveEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveRequest>(entity =>
            {
                entity.ToTable("LeaveRequest");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.LeaveType).HasMaxLength(50);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.TotalDays).HasColumnType("decimal(5,1)");
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.EmployeeId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.FromDate);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    public class LeaveRepository : PostgresDbRepository<LeaveRequest>, ILeaveRepository
    {
        public LeaveRepository(
            PostgresDbContext context,
            ILogger<LeaveRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(LeaveRequest);

        public override string GenerateId(LeaveRequest entity) => Guid.NewGuid().ToString();

        public Expression<Func<LeaveRequest, bool>> GetAllLeaveRequestsQuery(GetAllLeaveRequestsRequest request)
        {
            Expression<Func<LeaveRequest, bool>> filter = x => x.DocumentType == nameof(LeaveRequest);

            if (request.RequestParam == null)
                return filter;

            var req = request.RequestParam;

            if (!string.IsNullOrEmpty(req.LeaveRequestId))
                filter = filter.And(x => x.Id == req.LeaveRequestId);

            if (!string.IsNullOrEmpty(req.EmployeeId))
                filter = filter.And(x => x.EmployeeId == req.EmployeeId);

            if (!string.IsNullOrEmpty(req.Status))
                filter = filter.And(x => x.Status == req.Status);

            if (!string.IsNullOrEmpty(req.LeaveType))
                filter = filter.And(x => x.LeaveType == req.LeaveType);

            if (req.FromDate.HasValue)
                filter = filter.And(x => x.FromDate >= req.FromDate.Value);

            if (req.ToDate.HasValue)
                filter = filter.And(x => x.ToDate <= req.ToDate.Value);

            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var keyword = req.Keyword.ToLower().Trim();
                Expression<Func<LeaveRequest, bool>> keywordFilter = n => false;

                Expression<Func<LeaveRequest, bool>> empName = a => a.EmployeeName != null && a.EmployeeName.ToLower().Contains(keyword);
                Expression<Func<LeaveRequest, bool>> reason = a => a.Reason != null && a.Reason.ToLower().Contains(keyword);

                keywordFilter = keywordFilter.Or(empName).Or(reason);
                filter = filter.And(keywordFilter);
            }

            return filter;
        }

        public async Task<(IEnumerable<LeaveRequest> result, int count)> GetAllLeaveRequestsWithCountAsync(GetAllLeaveRequestsRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CreatedOn;
            return await GetItemsWithCountAsync(GetAllLeaveRequestsQuery(request), request, orderBy);
        }

        public async Task<LeaveRequest?> GetLeaveRequestAsync(GetAllLeaveRequestsRequest request)
        {
            return await GetItemAsync(GetAllLeaveRequestsQuery(request));
        }
    }
}
