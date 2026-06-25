using HRMS.Core.Postgres.Repositories;
using ExpenseFeature.Application.DTO;
using ExpenseFeature.Domain;

namespace ExpenseFeature.Application.Repository
{
    public interface IExpenseRepository : IPostgresRepository<ExpenseClaim>
    {
        Task<(IEnumerable<ExpenseClaim> result, int count)> GetAllExpensesWithCountAsync(GetAllExpensesRequest request);
        Task<ExpenseClaim?> GetExpenseAsync(GetAllExpensesRequest request);
    }
}
