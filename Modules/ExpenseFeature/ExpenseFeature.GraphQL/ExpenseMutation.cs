using HRMS.Shared.Application.DTOs;
using HRMS.Shared.Application.GraphQL;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using ExpenseFeature.Application.DTO;

namespace ExpenseFeature.GraphQL
{
    [ExtendObjectType(typeof(Mutation))]
    public class ExpenseMutation
    {
        [GraphQLName("createExpense")]
        public async Task<BaseResponse<CreateExpenseResponse>> CreateExpenseAsync(CreateExpenseRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("updateExpense")]
        public async Task<BaseResponse<UpdateExpenseResponse>> UpdateExpenseAsync(UpdateExpenseRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("approveExpense")]
        public async Task<BaseResponse<ApproveExpenseResponse>> ApproveExpenseAsync(ApproveExpenseRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("reimburseExpense")]
        public async Task<BaseResponse<ReimburseExpenseResponse>> ReimburseExpenseAsync(ReimburseExpenseRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);

        [GraphQLName("deleteExpense")]
        public async Task<BaseResponse<DeleteExpenseResponse>> DeleteExpenseAsync(DeleteExpenseRequest request, [Service] IMediator mediator)
            => await mediator.Send(request);
    }
}
