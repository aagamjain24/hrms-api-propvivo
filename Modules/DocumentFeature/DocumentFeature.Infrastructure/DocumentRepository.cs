using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using DocumentFeature.Application.DTO;
using DocumentFeature.Application.Repository;
using DocumentFeature.Domain;

namespace DocumentFeature.Infrastructure
{
    public class DocumentEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeDocument>(entity =>
            {
                entity.ToTable("EmployeeDocument");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.DocCategory).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.FileExtension).HasMaxLength(20);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.EmployeeId);
                entity.HasIndex(e => e.DocCategory);
                entity.HasIndex(e => e.Status);
                entity.OwnsOne(e => e.UserContext);
            });
        }
    }

    public class DocumentRepository : PostgresDbRepository<EmployeeDocument>, IDocumentRepository
    {
        public DocumentRepository(
            PostgresDbContext context,
            ILogger<DocumentRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(EmployeeDocument);

        public override string GenerateId(EmployeeDocument entity) => Guid.NewGuid().ToString();

        public Expression<Func<EmployeeDocument, bool>> GetAllDocumentsQuery(GetAllDocumentsRequest request)
        {
            Expression<Func<EmployeeDocument, bool>> filter = x => x.DocumentType == nameof(EmployeeDocument);

            if (request.RequestParam == null)
                return filter;

            var req = request.RequestParam;

            if (!string.IsNullOrEmpty(req.DocumentId))
                filter = filter.And(x => x.Id == req.DocumentId);

            if (!string.IsNullOrEmpty(req.EmployeeId))
                filter = filter.And(x => x.EmployeeId == req.EmployeeId);

            if (!string.IsNullOrEmpty(req.DocCategory))
                filter = filter.And(x => x.DocCategory == req.DocCategory);

            if (!string.IsNullOrEmpty(req.Status))
                filter = filter.And(x => x.Status == req.Status);

            if (!string.IsNullOrEmpty(req.Keyword))
            {
                var keyword = req.Keyword.ToLower().Trim();
                Expression<Func<EmployeeDocument, bool>> keywordFilter = n => false;

                Expression<Func<EmployeeDocument, bool>> docName = a => a.DocName != null && a.DocName.ToLower().Contains(keyword);
                Expression<Func<EmployeeDocument, bool>> empName = a => a.EmployeeName != null && a.EmployeeName.ToLower().Contains(keyword);
                Expression<Func<EmployeeDocument, bool>> desc = a => a.Description != null && a.Description.ToLower().Contains(keyword);

                keywordFilter = keywordFilter.Or(docName).Or(empName).Or(desc);
                filter = filter.And(keywordFilter);
            }

            return filter;
        }

        public async Task<(IEnumerable<EmployeeDocument> result, int count)> GetAllDocumentsWithCountAsync(GetAllDocumentsRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CreatedOn;
            return await GetItemsWithCountAsync(GetAllDocumentsQuery(request), request, orderBy);
        }

        public async Task<EmployeeDocument?> GetDocumentAsync(GetAllDocumentsRequest request)
        {
            return await GetItemAsync(GetAllDocumentsQuery(request));
        }
    }
}
