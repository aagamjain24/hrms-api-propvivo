using HRMS.Core.Postgres.Repositories;
using DocumentFeature.Application.DTO;
using DocumentFeature.Domain;

namespace DocumentFeature.Application.Repository
{
    public interface IDocumentRepository : IPostgresRepository<EmployeeDocument>
    {
        Task<(IEnumerable<EmployeeDocument> result, int count)> GetAllDocumentsWithCountAsync(GetAllDocumentsRequest request);

        Task<EmployeeDocument?> GetDocumentAsync(GetAllDocumentsRequest request);
    }
}
