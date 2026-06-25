using AutoMapper;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using RecruitmentFeature.Application.Repository;
using RecruitmentFeature.Domain;

namespace RecruitmentFeature.Application.DTO
{
    // ── Job Posting Handlers ──────────────────────────────────────────────────────

    public class CreateJobPostingHandler : IRequestHandler<CreateJobPostingRequest, BaseResponse<CreateJobPostingResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IJobPostingRepository _repo;
        public CreateJobPostingHandler(IMapper mapper, IJobPostingRepository repo) { _mapper = mapper; _repo = repo; }

        public async Task<BaseResponse<CreateJobPostingResponse>> Handle(CreateJobPostingRequest request, CancellationToken ct)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var posting = _mapper.Map<JobPosting>(request.RequestParam);
            posting = await _repo.AddItemAsync(posting);
            return new BaseResponse<CreateJobPostingResponse> { Data = new CreateJobPostingResponse { JobPostingId = posting?.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Insert, "Job Posting"), Success = true };
        }
    }

    public sealed class GetAllJobPostingsHandler : IRequestHandler<GetAllJobPostingsRequest, BaseResponsePagination<GetAllJobPostingsResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IJobPostingRepository _repo;
        public GetAllJobPostingsHandler(IJobPostingRepository repo, IMapper mapper) { _mapper = mapper; _repo = repo; }

        public async Task<BaseResponsePagination<GetAllJobPostingsResponse>> Handle(GetAllJobPostingsRequest request, CancellationToken ct)
        {
            if (request == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var response = new BaseResponsePagination<GetAllJobPostingsResponse>();
            (var postings, int count) = await _repo.GetAllJobPostingsWithCountAsync(request);
            if (postings != null && postings.Any())
            {
                var data = _mapper.Map<IReadOnlyList<JobPosting>, IReadOnlyList<GetAllJobPostingsItem>>(postings.ToList());
                response.Data = new GetAllJobPostingsResponse { JobPostings = data.ToList() };
                if (request.PageCriteria != null && request.PageCriteria.EnablePage)
                    response.Meta = new Meta { Skip = request.PageCriteria.Skip, Take = request.PageCriteria.PageSize, TotalCount = count };
            }
            response.Success = true; response.StatusCode = StatusCodes.Status200OK;
            return response;
        }
    }

    public sealed class UpdateJobPostingHandler : IRequestHandler<UpdateJobPostingRequest, BaseResponse<UpdateJobPostingResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IJobPostingRepository _repo;
        public UpdateJobPostingHandler(IMapper mapper, IJobPostingRepository repo) { _mapper = mapper; _repo = repo; }

        public async Task<BaseResponse<UpdateJobPostingResponse>> Handle(UpdateJobPostingRequest request, CancellationToken ct)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _repo.GetJobPostingAsync(new GetAllJobPostingsRequest { RequestParam = new GetAllJobPostingsDto { JobPostingId = request.RequestParam.JobPostingId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Job Posting"));
            var posting = _mapper.Map<JobPosting>(request.RequestParam);
            posting.PostedOn = existing.PostedOn; posting.UserContext = existing.UserContext;
            posting.CreatedOn = existing.CreatedOn; posting.CreatedByUserId = existing.CreatedByUserId;
            posting.CreatedByUserName = existing.CreatedByUserName;
            await _repo.UpdateItemAsync(existing.Id, posting);
            return new BaseResponse<UpdateJobPostingResponse> { Data = new UpdateJobPostingResponse { JobPostingId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Update, "Job Posting"), Success = true };
        }
    }

    public sealed class DeleteJobPostingHandler : IRequestHandler<DeleteJobPostingRequest, BaseResponse<DeleteJobPostingResponse>>
    {
        private readonly IJobPostingRepository _repo;
        public DeleteJobPostingHandler(IJobPostingRepository repo) { _repo = repo; }

        public async Task<BaseResponse<DeleteJobPostingResponse>> Handle(DeleteJobPostingRequest request, CancellationToken ct)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _repo.GetJobPostingAsync(new GetAllJobPostingsRequest { RequestParam = new GetAllJobPostingsDto { JobPostingId = request.RequestParam.JobPostingId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Job Posting"));
            await _repo.DeleteItemAsync(existing.Id);
            return new BaseResponse<DeleteJobPostingResponse> { Data = new DeleteJobPostingResponse { JobPostingId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Delete, "Job Posting"), Success = true };
        }
    }

    // ── Job Application Handlers ──────────────────────────────────────────────────

    public class CreateJobApplicationHandler : IRequestHandler<CreateJobApplicationRequest, BaseResponse<CreateJobApplicationResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IJobApplicationRepository _repo;
        public CreateJobApplicationHandler(IMapper mapper, IJobApplicationRepository repo) { _mapper = mapper; _repo = repo; }

        public async Task<BaseResponse<CreateJobApplicationResponse>> Handle(CreateJobApplicationRequest request, CancellationToken ct)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var app = _mapper.Map<JobApplication>(request.RequestParam);
            app = await _repo.AddItemAsync(app);
            return new BaseResponse<CreateJobApplicationResponse> { Data = new CreateJobApplicationResponse { ApplicationId = app?.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Insert, "Job Application"), Success = true };
        }
    }

    public sealed class GetAllJobApplicationsHandler : IRequestHandler<GetAllJobApplicationsRequest, BaseResponsePagination<GetAllJobApplicationsResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IJobApplicationRepository _repo;
        public GetAllJobApplicationsHandler(IJobApplicationRepository repo, IMapper mapper) { _mapper = mapper; _repo = repo; }

        public async Task<BaseResponsePagination<GetAllJobApplicationsResponse>> Handle(GetAllJobApplicationsRequest request, CancellationToken ct)
        {
            if (request == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var response = new BaseResponsePagination<GetAllJobApplicationsResponse>();
            (var apps, int count) = await _repo.GetAllJobApplicationsWithCountAsync(request);
            if (apps != null && apps.Any())
            {
                var data = _mapper.Map<IReadOnlyList<JobApplication>, IReadOnlyList<GetAllJobApplicationsItem>>(apps.ToList());
                response.Data = new GetAllJobApplicationsResponse { Applications = data.ToList() };
                if (request.PageCriteria != null && request.PageCriteria.EnablePage)
                    response.Meta = new Meta { Skip = request.PageCriteria.Skip, Take = request.PageCriteria.PageSize, TotalCount = count };
            }
            response.Success = true; response.StatusCode = StatusCodes.Status200OK;
            return response;
        }
    }

    public sealed class UpdateJobApplicationHandler : IRequestHandler<UpdateJobApplicationRequest, BaseResponse<UpdateJobApplicationResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IJobApplicationRepository _repo;
        public UpdateJobApplicationHandler(IMapper mapper, IJobApplicationRepository repo) { _mapper = mapper; _repo = repo; }

        public async Task<BaseResponse<UpdateJobApplicationResponse>> Handle(UpdateJobApplicationRequest request, CancellationToken ct)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _repo.GetJobApplicationAsync(new GetAllJobApplicationsRequest { RequestParam = new GetAllJobApplicationsDto { ApplicationId = request.RequestParam.ApplicationId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Job Application"));
            var app = _mapper.Map<JobApplication>(request.RequestParam);
            app.Status = existing.Status; app.AppliedOn = existing.AppliedOn;
            app.InterviewDate = existing.InterviewDate; app.OfferedSalary = existing.OfferedSalary;
            app.UserContext = existing.UserContext; app.CreatedOn = existing.CreatedOn;
            app.CreatedByUserId = existing.CreatedByUserId; app.CreatedByUserName = existing.CreatedByUserName;
            await _repo.UpdateItemAsync(existing.Id, app);
            return new BaseResponse<UpdateJobApplicationResponse> { Data = new UpdateJobApplicationResponse { ApplicationId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Update, "Job Application"), Success = true };
        }
    }

    public sealed class AdvanceApplicationHandler : IRequestHandler<AdvanceApplicationRequest, BaseResponse<AdvanceApplicationResponse>>
    {
        private readonly IJobApplicationRepository _repo;
        public AdvanceApplicationHandler(IJobApplicationRepository repo) { _repo = repo; }

        public async Task<BaseResponse<AdvanceApplicationResponse>> Handle(AdvanceApplicationRequest request, CancellationToken ct)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _repo.GetJobApplicationAsync(new GetAllJobApplicationsRequest { RequestParam = new GetAllJobApplicationsDto { ApplicationId = request.RequestParam.ApplicationId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Job Application"));
            existing.Status = request.RequestParam.Status;
            if (request.RequestParam.InterviewDate.HasValue) existing.InterviewDate = request.RequestParam.InterviewDate;
            if (request.RequestParam.OfferedSalary.HasValue) existing.OfferedSalary = request.RequestParam.OfferedSalary;
            if (!string.IsNullOrEmpty(request.RequestParam.RejectionReason)) existing.RejectionReason = request.RequestParam.RejectionReason;
            if (!string.IsNullOrEmpty(request.RequestParam.Notes)) existing.Notes = request.RequestParam.Notes;
            existing.ModifiedOn = DateTime.UtcNow;
            await _repo.UpdateItemAsync(existing.Id, existing);
            return new BaseResponse<AdvanceApplicationResponse> { Data = new AdvanceApplicationResponse { ApplicationId = existing.Id, Status = existing.Status }, StatusCode = StatusCodes.Status200OK, Message = "Application stage updated.", Success = true };
        }
    }

    public sealed class DeleteJobApplicationHandler : IRequestHandler<DeleteJobApplicationRequest, BaseResponse<DeleteJobApplicationResponse>>
    {
        private readonly IJobApplicationRepository _repo;
        public DeleteJobApplicationHandler(IJobApplicationRepository repo) { _repo = repo; }

        public async Task<BaseResponse<DeleteJobApplicationResponse>> Handle(DeleteJobApplicationRequest request, CancellationToken ct)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _repo.GetJobApplicationAsync(new GetAllJobApplicationsRequest { RequestParam = new GetAllJobApplicationsDto { ApplicationId = request.RequestParam.ApplicationId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Job Application"));
            await _repo.DeleteItemAsync(existing.Id);
            return new BaseResponse<DeleteJobApplicationResponse> { Data = new DeleteJobApplicationResponse { ApplicationId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Delete, "Job Application"), Success = true };
        }
    }
}
