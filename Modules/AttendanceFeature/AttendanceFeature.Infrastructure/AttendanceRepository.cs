using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using AttendanceFeature.Application.DTO;
using AttendanceFeature.Application.Repository;
using AttendanceFeature.Domain;

namespace AttendanceFeature.Infrastructure
{
    public class AttendanceEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.ToTable("Attendance");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.ShiftType).HasMaxLength(50);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.EmployeeId);
                entity.HasIndex(e => e.AttendanceDate);
                entity.HasIndex(e => e.Status);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    public class AttendanceRepository : PostgresDbRepository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(
            PostgresDbContext context,
            ILogger<AttendanceRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(Attendance);

        public override string GenerateId(Attendance entity) => Guid.NewGuid().ToString();

        public Expression<Func<Attendance, bool>> GetAllAttendanceQuery(GetAllAttendanceRequest request)
        {
            Expression<Func<Attendance, bool>> filter = x => x.DocumentType == nameof(Attendance);

            if (request.RequestParam == null)
                return filter;

            var req = request.RequestParam;

            if (!string.IsNullOrEmpty(req.AttendanceId))
                filter = filter.And(x => x.Id == req.AttendanceId);

            if (!string.IsNullOrEmpty(req.EmployeeId))
                filter = filter.And(x => x.EmployeeId == req.EmployeeId);

            if (!string.IsNullOrEmpty(req.Status))
                filter = filter.And(x => x.Status == req.Status);

            if (req.FromDate.HasValue)
                filter = filter.And(x => x.AttendanceDate >= req.FromDate.Value);

            if (req.ToDate.HasValue)
                filter = filter.And(x => x.AttendanceDate <= req.ToDate.Value);

            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var keyword = req.Keyword.ToLower().Trim();
                Expression<Func<Attendance, bool>> keywordFilter = n => false;

                Expression<Func<Attendance, bool>> empName = a => a.EmployeeName != null && a.EmployeeName.ToLower().Contains(keyword);
                Expression<Func<Attendance, bool>> location = a => a.Location != null && a.Location.ToLower().Contains(keyword);

                keywordFilter = keywordFilter.Or(empName).Or(location);
                filter = filter.And(keywordFilter);
            }

            return filter;
        }

        public async Task<(IEnumerable<Attendance> result, int count)> GetAllAttendanceWithCountAsync(GetAllAttendanceRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.AttendanceDate;
            return await GetItemsWithCountAsync(GetAllAttendanceQuery(request), request, orderBy);
        }

        public async Task<Attendance?> GetAttendanceAsync(GetAllAttendanceRequest request)
        {
            return await GetItemAsync(GetAllAttendanceQuery(request));
        }
    }
}
