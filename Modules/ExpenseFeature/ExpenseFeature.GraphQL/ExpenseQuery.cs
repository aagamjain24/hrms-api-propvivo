using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using ExpenseFeature.Application.DTO;

namespace ExpenseFeature.GraphQL
{
    [ExtendObjectType(typeof(Query))]
    public class ExpenseQuery
    {
        [GraphQLName("getAllExpenses")]
        public async Task<BaseResponsePagination<GetAllExpensesResponse>> GetAllExpensesAsync(GetAllExpensesRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);
    }
}
