using AutoMapper;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using PayrollFeature.Application.Repository;
using PayrollFeature.Domain;

namespace PayrollFeature.Application.DTO
{
    public class CreatePayrollHandler : IRequestHandler<CreatePayrollRequest, BaseResponse<CreatePayrollResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IPayrollRepository _payrollRepository;

        public CreatePayrollHandler(IMapper mapper, IPayrollRepository payrollRepository)
        {
            _mapper = mapper;
            _payrollRepository = payrollRepository;
        }

        public async Task<BaseResponse<CreatePayrollResponse>> Handle(CreatePayrollRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var record = _mapper.Map<PayrollRecord>(request.RequestParam);
            record = await _payrollRepository.AddItemAsync(record);

            return new BaseResponse<CreatePayrollResponse>
            {
                Data = new CreatePayrollResponse { PayrollId = record?.Id },
                StatusCode = StatusCodes.Status200OK,
                Message = string.Format(Messaging.Insert, "PayrollRecord"),
                Success = true
            };
        }
    }

    public sealed class GetAllPayrollsHandler : IRequestHandler<GetAllPayrollsRequest, BaseResponsePagination<GetAllPayrollsResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IPayrollRepository _payrollRepository;

        public GetAllPayrollsHandler(IPayrollRepository payrollRepository, IMapper mapper)
        {
            _mapper = mapper;
            _payrollRepository = payrollRepository;
        }

        public async Task<BaseResponsePagination<GetAllPayrollsResponse>> Handle(GetAllPayrollsRequest request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var response = new BaseResponsePagination<GetAllPayrollsResponse>();
            (var records, int count) = await _payrollRepository.GetAllPayrollsWithCountAsync(request);

            if (records != null && records.Any())
            {
                var data = _mapper.Map<IReadOnlyList<PayrollRecord>, IReadOnlyList<GetAllPayrollsItem>>(records.ToList());
                response.Data = new GetAllPayrollsResponse { PayrollRecords = data.ToList() };

                if (request.PageCriteria != null && request.PageCriteria.EnablePage)
                {
                    response.Meta = new Meta
                    {
                        Skip = request.PageCriteria.Skip,
                        Take = request.PageCriteria.PageSize,
                        TotalCount = count
                    };
                }
            }

            response.Success = true;
            response.StatusCode = StatusCodes.Status200OK;
            return response;
        }
    }

    public sealed class UpdatePayrollHandler : IRequestHandler<UpdatePayrollRequest, BaseResponse<UpdatePayrollResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IPayrollRepository _payrollRepository;

        public UpdatePayrollHandler(IMapper mapper, IPayrollRepository payrollRepository)
        {
            _mapper = mapper;
            _payrollRepository = payrollRepository;
        }

        public async Task<BaseResponse<UpdatePayrollResponse>> Handle(UpdatePayrollRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var existing = await _payrollRepository.GetPayrollAsync(new GetAllPayrollsRequest
            {
                RequestParam = new GetAllPayrollsDto { PayrollId = request.RequestParam.PayrollId }
            });

            if (existing == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, "PayrollRecord"));

            var record = _mapper.Map<PayrollRecord>(request.RequestParam);
            record.UserContext = existing.UserContext;
            record.CreatedOn = existing.CreatedOn;
            record.CreatedByUserId = existing.CreatedByUserId;
            record.CreatedByUserName = existing.CreatedByUserName;
            record.PaymentDate = existing.PaymentDate;

            await _payrollRepository.UpdateItemAsync(existing.Id, record);

            return new BaseResponse<UpdatePayrollResponse>
            {
                Data = new UpdatePayrollResponse { PayrollId = existing.Id },
                StatusCode = StatusCodes.Status200OK,
                Message = string.Format(Messaging.Update, "PayrollRecord"),
                Success = true
            };
        }
    }

    public sealed class ProcessPayrollHandler : IRequestHandler<ProcessPayrollRequest, BaseResponse<ProcessPayrollResponse>>
    {
        private readonly IPayrollRepository _payrollRepository;

        public ProcessPayrollHandler(IPayrollRepository payrollRepository)
        {
            _payrollRepository = payrollRepository;
        }

        public async Task<BaseResponse<ProcessPayrollResponse>> Handle(ProcessPayrollRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var existing = await _payrollRepository.GetPayrollAsync(new GetAllPayrollsRequest
            {
                RequestParam = new GetAllPayrollsDto { PayrollId = request.RequestParam.PayrollId }
            });

            if (existing == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, "PayrollRecord"));

            existing.PaymentStatus = "Processed";
            existing.PaymentDate = request.RequestParam.PaymentDate ?? DateTime.UtcNow;
            existing.PaymentMode = request.RequestParam.PaymentMode ?? existing.PaymentMode;
            existing.ModifiedOn = DateTime.UtcNow;

            await _payrollRepository.UpdateItemAsync(existing.Id, existing);

            return new BaseResponse<ProcessPayrollResponse>
            {
                Data = new ProcessPayrollResponse { PayrollId = existing.Id, PaymentStatus = "Processed" },
                StatusCode = StatusCodes.Status200OK,
                Message = "Payroll processed successfully.",
                Success = true
            };
        }
    }

    public sealed class DeletePayrollHandler : IRequestHandler<DeletePayrollRequest, BaseResponse<DeletePayrollResponse>>
    {
        private readonly IPayrollRepository _payrollRepository;

        public DeletePayrollHandler(IPayrollRepository payrollRepository)
        {
            _payrollRepository = payrollRepository;
        }

        public async Task<BaseResponse<DeletePayrollResponse>> Handle(DeletePayrollRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var existing = await _payrollRepository.GetPayrollAsync(new GetAllPayrollsRequest
            {
                RequestParam = new GetAllPayrollsDto { PayrollId = request.RequestParam.PayrollId }
            });

            if (existing == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, "PayrollRecord"));

            await _payrollRepository.DeleteItemAsync(existing.Id);

            return new BaseResponse<DeletePayrollResponse>
            {
                Data = new DeletePayrollResponse { PayrollId = existing.Id },
                StatusCode = StatusCodes.Status200OK,
                Message = string.Format(Messaging.Delete, "PayrollRecord"),
                Success = true
            };
        }
    }
}
