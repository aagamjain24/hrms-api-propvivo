using AutoMapper;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using ExpenseFeature.Application.Repository;
using ExpenseFeature.Domain;

namespace ExpenseFeature.Application.DTO
{
    public class CreateExpenseHandler : IRequestHandler<CreateExpenseRequest, BaseResponse<CreateExpenseResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IExpenseRepository _expenseRepository;
        public CreateExpenseHandler(IMapper mapper, IExpenseRepository expenseRepository) { _mapper = mapper; _expenseRepository = expenseRepository; }

        public async Task<BaseResponse<CreateExpenseResponse>> Handle(CreateExpenseRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var expense = _mapper.Map<ExpenseClaim>(request.RequestParam);
            expense = await _expenseRepository.AddItemAsync(expense);
            return new BaseResponse<CreateExpenseResponse> { Data = new CreateExpenseResponse { ExpenseId = expense?.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Insert, "Expense"), Success = true };
        }
    }

    public sealed class GetAllExpensesHandler : IRequestHandler<GetAllExpensesRequest, BaseResponsePagination<GetAllExpensesResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IExpenseRepository _expenseRepository;
        public GetAllExpensesHandler(IExpenseRepository expenseRepository, IMapper mapper) { _mapper = mapper; _expenseRepository = expenseRepository; }

        public async Task<BaseResponsePagination<GetAllExpensesResponse>> Handle(GetAllExpensesRequest request, CancellationToken cancellationToken)
        {
            if (request == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var response = new BaseResponsePagination<GetAllExpensesResponse>();
            (var expenses, int count) = await _expenseRepository.GetAllExpensesWithCountAsync(request);
            if (expenses != null && expenses.Any())
            {
                var data = _mapper.Map<IReadOnlyList<ExpenseClaim>, IReadOnlyList<GetAllExpensesItem>>(expenses.ToList());
                response.Data = new GetAllExpensesResponse { Expenses = data.ToList() };
                if (request.PageCriteria != null && request.PageCriteria.EnablePage)
                    response.Meta = new Meta { Skip = request.PageCriteria.Skip, Take = request.PageCriteria.PageSize, TotalCount = count };
            }
            response.Success = true; response.StatusCode = StatusCodes.Status200OK;
            return response;
        }
    }

    public sealed class UpdateExpenseHandler : IRequestHandler<UpdateExpenseRequest, BaseResponse<UpdateExpenseResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IExpenseRepository _expenseRepository;
        public UpdateExpenseHandler(IMapper mapper, IExpenseRepository expenseRepository) { _mapper = mapper; _expenseRepository = expenseRepository; }

        public async Task<BaseResponse<UpdateExpenseResponse>> Handle(UpdateExpenseRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _expenseRepository.GetExpenseAsync(new GetAllExpensesRequest { RequestParam = new GetAllExpensesDto { ExpenseId = request.RequestParam.ExpenseId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Expense"));
            var expense = _mapper.Map<ExpenseClaim>(request.RequestParam);
            expense.Status = existing.Status; expense.SubmittedOn = existing.SubmittedOn;
            expense.UserContext = existing.UserContext; expense.CreatedOn = existing.CreatedOn;
            expense.CreatedByUserId = existing.CreatedByUserId; expense.CreatedByUserName = existing.CreatedByUserName;
            await _expenseRepository.UpdateItemAsync(existing.Id, expense);
            return new BaseResponse<UpdateExpenseResponse> { Data = new UpdateExpenseResponse { ExpenseId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Update, "Expense"), Success = true };
        }
    }

    public sealed class ApproveExpenseHandler : IRequestHandler<ApproveExpenseRequest, BaseResponse<ApproveExpenseResponse>>
    {
        private readonly IExpenseRepository _expenseRepository;
        public ApproveExpenseHandler(IExpenseRepository expenseRepository) { _expenseRepository = expenseRepository; }

        public async Task<BaseResponse<ApproveExpenseResponse>> Handle(ApproveExpenseRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _expenseRepository.GetExpenseAsync(new GetAllExpensesRequest { RequestParam = new GetAllExpensesDto { ExpenseId = request.RequestParam.ExpenseId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Expense"));
            existing.Status = request.RequestParam.Action?.ToLower() == "approve" ? "Approved" : "Rejected";
            existing.ApprovedBy = request.RequestParam.ApprovedBy;
            existing.ApproverComment = request.RequestParam.ApproverComment;
            existing.ApprovedOn = DateTime.UtcNow;
            existing.ModifiedOn = DateTime.UtcNow;
            await _expenseRepository.UpdateItemAsync(existing.Id, existing);
            return new BaseResponse<ApproveExpenseResponse> { Data = new ApproveExpenseResponse { ExpenseId = existing.Id, Status = existing.Status }, StatusCode = StatusCodes.Status200OK, Message = $"Expense {existing.Status!.ToLower()} successfully.", Success = true };
        }
    }

    public sealed class ReimburseExpenseHandler : IRequestHandler<ReimburseExpenseRequest, BaseResponse<ReimburseExpenseResponse>>
    {
        private readonly IExpenseRepository _expenseRepository;
        public ReimburseExpenseHandler(IExpenseRepository expenseRepository) { _expenseRepository = expenseRepository; }

        public async Task<BaseResponse<ReimburseExpenseResponse>> Handle(ReimburseExpenseRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _expenseRepository.GetExpenseAsync(new GetAllExpensesRequest { RequestParam = new GetAllExpensesDto { ExpenseId = request.RequestParam.ExpenseId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Expense"));
            existing.Status = "Reimbursed";
            existing.ReimbursedAmount = request.RequestParam.ReimbursedAmount ?? existing.Amount;
            existing.ReimbursedOn = DateTime.UtcNow;
            existing.PaymentMode = request.RequestParam.PaymentMode ?? existing.PaymentMode;
            existing.ModifiedOn = DateTime.UtcNow;
            await _expenseRepository.UpdateItemAsync(existing.Id, existing);
            return new BaseResponse<ReimburseExpenseResponse> { Data = new ReimburseExpenseResponse { ExpenseId = existing.Id, Status = "Reimbursed" }, StatusCode = StatusCodes.Status200OK, Message = "Expense reimbursed successfully.", Success = true };
        }
    }

    public sealed class DeleteExpenseHandler : IRequestHandler<DeleteExpenseRequest, BaseResponse<DeleteExpenseResponse>>
    {
        private readonly IExpenseRepository _expenseRepository;
        public DeleteExpenseHandler(IExpenseRepository expenseRepository) { _expenseRepository = expenseRepository; }

        public async Task<BaseResponse<DeleteExpenseResponse>> Handle(DeleteExpenseRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _expenseRepository.GetExpenseAsync(new GetAllExpensesRequest { RequestParam = new GetAllExpensesDto { ExpenseId = request.RequestParam.ExpenseId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Expense"));
            await _expenseRepository.DeleteItemAsync(existing.Id);
            return new BaseResponse<DeleteExpenseResponse> { Data = new DeleteExpenseResponse { ExpenseId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Delete, "Expense"), Success = true };
        }
    }
}
