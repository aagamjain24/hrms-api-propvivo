using AutoMapper;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using LeaveFeature.Application.Repository;
using LeaveFeature.Domain;

namespace LeaveFeature.Application.DTO
{
    public class CreateLeaveHandler : IRequestHandler<CreateLeaveRequest, BaseResponse<CreateLeaveResponse>>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveRepository _leaveRepository;

        public CreateLeaveHandler(IMapper mapper, ILeaveRepository leaveRepository)
        {
            _mapper = mapper;
            _leaveRepository = leaveRepository;
        }

        public async Task<BaseResponse<CreateLeaveResponse>> Handle(CreateLeaveRequest request, CancellationToken cancellationToken)
        {
            if (request == null || request.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var leave = _mapper.Map<LeaveRequest>(request.RequestParam);
            leave = await _leaveRepository.AddItemAsync(leave);

            return new BaseResponse<CreateLeaveResponse>
            {
                Data = new CreateLeaveResponse { LeaveRequestId = leave?.Id },
                StatusCode = StatusCodes.Status200OK,
                Message = string.Format(Messaging.Insert, "LeaveRequest"),
                Success = true
            };
        }
    }

    public sealed class GetAllLeaveRequestsHandler : IRequestHandler<GetAllLeaveRequestsRequest, BaseResponsePagination<GetAllLeaveRequestsResponse>>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveRepository _leaveRepository;

        public GetAllLeaveRequestsHandler(ILeaveRepository leaveRepository, IMapper mapper)
        {
            _mapper = mapper;
            _leaveRepository = leaveRepository;
        }

        public async Task<BaseResponsePagination<GetAllLeaveRequestsResponse>> Handle(GetAllLeaveRequestsRequest request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var response = new BaseResponsePagination<GetAllLeaveRequestsResponse>();
            (var leaves, int count) = await _leaveRepository.GetAllLeaveRequestsWithCountAsync(request);

            if (leaves != null && leaves.Any())
            {
                var data = _mapper.Map<IReadOnlyList<LeaveRequest>, IReadOnlyList<GetAllLeaveRequestsItem>>(leaves.ToList());
                response.Data = new GetAllLeaveRequestsResponse { LeaveRequests = data.ToList() };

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

    public sealed class UpdateLeaveHandler : IRequestHandler<UpdateLeaveRequest, BaseResponse<UpdateLeaveResponse>>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveRepository _leaveRepository;

        public UpdateLeaveHandler(IMapper mapper, ILeaveRepository leaveRepository)
        {
            _mapper = mapper;
            _leaveRepository = leaveRepository;
        }

        public async Task<BaseResponse<UpdateLeaveResponse>> Handle(UpdateLeaveRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var existing = await _leaveRepository.GetLeaveRequestAsync(new GetAllLeaveRequestsRequest
            {
                RequestParam = new GetAllLeaveRequestsDto { LeaveRequestId = request.RequestParam.LeaveRequestId }
            });

            if (existing == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, "LeaveRequest"));

            var leave = _mapper.Map<LeaveRequest>(request.RequestParam);
            leave.Status = existing.Status;
            leave.ApprovalLevel = existing.ApprovalLevel;
            leave.UserContext = existing.UserContext;
            leave.CreatedOn = existing.CreatedOn;
            leave.CreatedByUserId = existing.CreatedByUserId;
            leave.CreatedByUserName = existing.CreatedByUserName;

            await _leaveRepository.UpdateItemAsync(existing.Id, leave);

            return new BaseResponse<UpdateLeaveResponse>
            {
                Data = new UpdateLeaveResponse { LeaveRequestId = existing.Id },
                StatusCode = StatusCodes.Status200OK,
                Message = string.Format(Messaging.Update, "LeaveRequest"),
                Success = true
            };
        }
    }

    public sealed class ApproveLeaveHandler : IRequestHandler<ApproveLeaveRequest, BaseResponse<ApproveLeaveResponse>>
    {
        private readonly ILeaveRepository _leaveRepository;

        public ApproveLeaveHandler(ILeaveRepository leaveRepository)
        {
            _leaveRepository = leaveRepository;
        }

        public async Task<BaseResponse<ApproveLeaveResponse>> Handle(ApproveLeaveRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var existing = await _leaveRepository.GetLeaveRequestAsync(new GetAllLeaveRequestsRequest
            {
                RequestParam = new GetAllLeaveRequestsDto { LeaveRequestId = request.RequestParam.LeaveRequestId }
            });

            if (existing == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, "LeaveRequest"));

            var isApprove = request.RequestParam.Action?.ToLower() == "approve";
            existing.Status = isApprove ? "Approved" : "Rejected";
            existing.ApprovedBy = request.RequestParam.ApprovedBy;
            existing.ApproverComment = request.RequestParam.ApproverComment;
            existing.ApprovedOn = DateTime.UtcNow;
            existing.ApprovalLevel = request.RequestParam.ApprovalLevel ?? existing.ApprovalLevel;
            existing.ModifiedOn = DateTime.UtcNow;

            await _leaveRepository.UpdateItemAsync(existing.Id, existing);

            return new BaseResponse<ApproveLeaveResponse>
            {
                Data = new ApproveLeaveResponse { LeaveRequestId = existing.Id, Status = existing.Status },
                StatusCode = StatusCodes.Status200OK,
                Message = $"Leave request {existing.Status.ToLower()} successfully.",
                Success = true
            };
        }
    }

    public sealed class DeleteLeaveHandler : IRequestHandler<DeleteLeaveRequest, BaseResponse<DeleteLeaveResponse>>
    {
        private readonly ILeaveRepository _leaveRepository;

        public DeleteLeaveHandler(ILeaveRepository leaveRepository)
        {
            _leaveRepository = leaveRepository;
        }

        public async Task<BaseResponse<DeleteLeaveResponse>> Handle(DeleteLeaveRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var existing = await _leaveRepository.GetLeaveRequestAsync(new GetAllLeaveRequestsRequest
            {
                RequestParam = new GetAllLeaveRequestsDto { LeaveRequestId = request.RequestParam.LeaveRequestId }
            });

            if (existing == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, "LeaveRequest"));

            await _leaveRepository.DeleteItemAsync(existing.Id);

            return new BaseResponse<DeleteLeaveResponse>
            {
                Data = new DeleteLeaveResponse { LeaveRequestId = existing.Id },
                StatusCode = StatusCodes.Status200OK,
                Message = string.Format(Messaging.Delete, "LeaveRequest"),
                Success = true
            };
        }
    }
}
