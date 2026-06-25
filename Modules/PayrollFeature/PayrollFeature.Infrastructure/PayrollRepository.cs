using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using PayrollFeature.Application.DTO;
using PayrollFeature.Application.Repository;
using PayrollFeature.Domain;

namespace PayrollFeature.Infrastructure
{
    public class PayrollEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PayrollRecord>(entity =>
            {
                entity.ToTable("PayrollRecord");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.PaymentStatus).HasMaxLength(50);
                entity.Property(e => e.PaymentMode).HasMaxLength(50);
                entity.Property(e => e.BasicSalary).HasColumnType("decimal(18,2)");
                entity.Property(e => e.HouseRentAllowance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TransportAllowance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.MedicalAllowance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.OtherAllowances).HasColumnType("decimal(18,2)");
                entity.Property(e => e.GrossEarnings).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ProvidentFund).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ProfessionalTax).HasColumnType("decimal(18,2)");
                entity.Property(e => e.IncomeTax).HasColumnType("decimal(18,2)");
                entity.Property(e => e.OtherDeductions).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalDeductions).HasColumnType("decimal(18,2)");
                entity.Property(e => e.NetPay).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.EmployeeId);
                entity.HasIndex(e => e.PaymentStatus);
                entity.HasIndex(e => e.PayPeriodStart);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    public class PayrollRepository : PostgresDbRepository<PayrollRecord>, IPayrollRepository
    {
        public PayrollRepository(
            PostgresDbContext context,
            ILogger<PayrollRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(PayrollRecord);
        public override string GenerateId(PayrollRecord entity) => Guid.NewGuid().ToString();

        private Expression<Func<PayrollRecord, bool>> BuildQuery(GetAllPayrollsRequest request)
        {
            Expression<Func<PayrollRecord, bool>> filter = x => x.DocumentType == nameof(PayrollRecord);

            if (request.RequestParam == null) return filter;
            var req = request.RequestParam;

            if (!string.IsNullOrEmpty(req.PayrollId))
                filter = filter.And(x => x.Id == req.PayrollId);

            if (!string.IsNullOrEmpty(req.EmployeeId))
                filter = filter.And(x => x.EmployeeId == req.EmployeeId);

            if (!string.IsNullOrEmpty(req.PaymentStatus))
                filter = filter.And(x => x.PaymentStatus == req.PaymentStatus);

            if (req.FromDate.HasValue)
                filter = filter.And(x => x.PayPeriodStart >= req.FromDate.Value);

            if (req.ToDate.HasValue)
                filter = filter.And(x => x.PayPeriodEnd <= req.ToDate.Value);

            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var kw = req.Keyword.ToLower().Trim();
                Expression<Func<PayrollRecord, bool>> kwFilter = n => false;
                kwFilter = kwFilter
                    .Or(a => a.EmployeeName != null && a.EmployeeName.ToLower().Contains(kw))
                    .Or(a => a.Remarks != null && a.Remarks.ToLower().Contains(kw));
                filter = filter.And(kwFilter);
            }

            return filter;
        }

        public async Task<(IEnumerable<PayrollRecord> result, int count)> GetAllPayrollsWithCountAsync(GetAllPayrollsRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.PayPeriodStart;
            return await GetItemsWithCountAsync(BuildQuery(request), request, orderBy);
        }

        public async Task<PayrollRecord?> GetPayrollAsync(GetAllPayrollsRequest request)
        {
            return await GetItemAsync(BuildQuery(request));
        }
    }
}
