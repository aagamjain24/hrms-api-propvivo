using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using ExpenseFeature.Application.DTO;
using ExpenseFeature.Application.Repository;
using ExpenseFeature.Domain;

namespace ExpenseFeature.Infrastructure
{
    public class ExpenseEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExpenseClaim>(entity =>
            {
                entity.ToTable("ExpenseClaim");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Currency).HasMaxLength(10);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ReimbursedAmount).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.EmployeeId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.ExpenseDate);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    public class ExpenseRepository : PostgresDbRepository<ExpenseClaim>, IExpenseRepository
    {
        public ExpenseRepository(
            PostgresDbContext context,
            ILogger<ExpenseRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(ExpenseClaim);

        public override string GenerateId(ExpenseClaim entity) => Guid.NewGuid().ToString();

        private Expression<Func<ExpenseClaim, bool>> BuildQuery(GetAllExpensesRequest request)
        {
            Expression<Func<ExpenseClaim, bool>> filter = x => x.DocumentType == nameof(ExpenseClaim);

            if (request.RequestParam == null)
                return filter;

            var req = request.RequestParam;

            if (!string.IsNullOrEmpty(req.ExpenseId))
                filter = filter.And(x => x.Id == req.ExpenseId);

            if (!string.IsNullOrEmpty(req.EmployeeId))
                filter = filter.And(x => x.EmployeeId == req.EmployeeId);

            if (!string.IsNullOrEmpty(req.Status))
                filter = filter.And(x => x.Status == req.Status);

            if (!string.IsNullOrEmpty(req.Category))
                filter = filter.And(x => x.Category == req.Category);

            if (req.FromDate.HasValue)
                filter = filter.And(x => x.ExpenseDate >= req.FromDate.Value);

            if (req.ToDate.HasValue)
                filter = filter.And(x => x.ExpenseDate <= req.ToDate.Value);

            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var keyword = req.Keyword.ToLower().Trim();
                Expression<Func<ExpenseClaim, bool>> keywordFilter = n => false;
                keywordFilter = keywordFilter
                    .Or(a => a.EmployeeName != null && a.EmployeeName.ToLower().Contains(keyword))
                    .Or(a => a.Description != null && a.Description.ToLower().Contains(keyword))
                    .Or(a => a.ProjectCode != null && a.ProjectCode.ToLower().Contains(keyword));
                filter = filter.And(keywordFilter);
            }

            return filter;
        }

        public async Task<(IEnumerable<ExpenseClaim> result, int count)> GetAllExpensesWithCountAsync(GetAllExpensesRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CreatedOn;
            return await GetItemsWithCountAsync(BuildQuery(request), request, orderBy);
        }

        public async Task<ExpenseClaim?> GetExpenseAsync(GetAllExpensesRequest request)
        {
            return await GetItemAsync(BuildQuery(request));
        }
    }
}
