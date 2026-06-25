using AutoMapper;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using TrainingFeature.Application.Repository;
using TrainingFeature.Domain;

namespace TrainingFeature.Application.DTO
{
    public class CreateTrainingHandler : IRequestHandler<CreateTrainingRequest, BaseResponse<CreateTrainingResponse>>
    {
        private readonly IMapper _mapper;
        private readonly ITrainingRepository _repo;
        public CreateTrainingHandler(IMapper mapper, ITrainingRepository repo) { _mapper = mapper; _repo = repo; }

        public async Task<BaseResponse<CreateTrainingResponse>> Handle(CreateTrainingRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var record = _mapper.Map<TrainingRecord>(request.RequestParam);
            record = await _repo.AddItemAsync(record);
            return new BaseResponse<CreateTrainingResponse> { Data = new CreateTrainingResponse { TrainingId = record?.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Insert, "Training"), Success = true };
        }
    }

    public sealed class GetAllTrainingsHandler : IRequestHandler<GetAllTrainingsRequest, BaseResponsePagination<GetAllTrainingsResponse>>
    {
        private readonly IMapper _mapper;
        private readonly ITrainingRepository _repo;
        public GetAllTrainingsHandler(ITrainingRepository repo, IMapper mapper) { _mapper = mapper; _repo = repo; }

        public async Task<BaseResponsePagination<GetAllTrainingsResponse>> Handle(GetAllTrainingsRequest request, CancellationToken cancellationToken)
        {
            if (request == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var response = new BaseResponsePagination<GetAllTrainingsResponse>();
            (var records, int count) = await _repo.GetAllTrainingsWithCountAsync(request);
            if (records != null && records.Any())
            {
                var data = _mapper.Map<IReadOnlyList<TrainingRecord>, IReadOnlyList<GetAllTrainingsItem>>(records.ToList());
                response.Data = new GetAllTrainingsResponse { Trainings = data.ToList() };
                if (request.PageCriteria != null && request.PageCriteria.EnablePage)
                    response.Meta = new Meta { Skip = request.PageCriteria.Skip, Take = request.PageCriteria.PageSize, TotalCount = count };
            }
            response.Success = true; response.StatusCode = StatusCodes.Status200OK;
            return response;
        }
    }

    public sealed class UpdateTrainingHandler : IRequestHandler<UpdateTrainingRequest, BaseResponse<UpdateTrainingResponse>>
    {
        private readonly IMapper _mapper;
        private readonly ITrainingRepository _repo;
        public UpdateTrainingHandler(IMapper mapper, ITrainingRepository repo) { _mapper = mapper; _repo = repo; }

        public async Task<BaseResponse<UpdateTrainingResponse>> Handle(UpdateTrainingRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _repo.GetTrainingAsync(new GetAllTrainingsRequest { RequestParam = new GetAllTrainingsDto { TrainingId = request.RequestParam.TrainingId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Training"));
            var record = _mapper.Map<TrainingRecord>(request.RequestParam);
            record.Status = existing.Status; record.Score = existing.Score;
            record.CompletedOn = existing.CompletedOn; record.CertificateUrl = existing.CertificateUrl;
            record.Feedback = existing.Feedback; record.UserContext = existing.UserContext;
            record.CreatedOn = existing.CreatedOn; record.CreatedByUserId = existing.CreatedByUserId;
            record.CreatedByUserName = existing.CreatedByUserName;
            await _repo.UpdateItemAsync(existing.Id, record);
            return new BaseResponse<UpdateTrainingResponse> { Data = new UpdateTrainingResponse { TrainingId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Update, "Training"), Success = true };
        }
    }

    public sealed class CompleteTrainingHandler : IRequestHandler<CompleteTrainingRequest, BaseResponse<CompleteTrainingResponse>>
    {
        private readonly ITrainingRepository _repo;
        public CompleteTrainingHandler(ITrainingRepository repo) { _repo = repo; }

        public async Task<BaseResponse<CompleteTrainingResponse>> Handle(CompleteTrainingRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _repo.GetTrainingAsync(new GetAllTrainingsRequest { RequestParam = new GetAllTrainingsDto { TrainingId = request.RequestParam.TrainingId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Training"));
            existing.Status = "Completed";
            existing.Score = request.RequestParam.Score;
            existing.CertificateUrl = request.RequestParam.CertificateUrl;
            existing.Feedback = request.RequestParam.Feedback;
            existing.CompletedOn = request.RequestParam.CompletedOn ?? DateTime.UtcNow;
            existing.ModifiedOn = DateTime.UtcNow;
            await _repo.UpdateItemAsync(existing.Id, existing);
            bool passed = existing.PassingScore.HasValue && existing.Score.HasValue && existing.Score >= existing.PassingScore;
            return new BaseResponse<CompleteTrainingResponse> { Data = new CompleteTrainingResponse { TrainingId = existing.Id, Passed = passed }, StatusCode = StatusCodes.Status200OK, Message = "Training marked as completed.", Success = true };
        }
    }

    public sealed class UpdateTrainingStatusHandler : IRequestHandler<UpdateTrainingStatusRequest, BaseResponse<UpdateTrainingStatusResponse>>
    {
        private readonly ITrainingRepository _repo;
        public UpdateTrainingStatusHandler(ITrainingRepository repo) { _repo = repo; }

        public async Task<BaseResponse<UpdateTrainingStatusResponse>> Handle(UpdateTrainingStatusRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _repo.GetTrainingAsync(new GetAllTrainingsRequest { RequestParam = new GetAllTrainingsDto { TrainingId = request.RequestParam.TrainingId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Training"));
            existing.Status = request.RequestParam.Status;
            existing.ModifiedOn = DateTime.UtcNow;
            await _repo.UpdateItemAsync(existing.Id, existing);
            return new BaseResponse<UpdateTrainingStatusResponse> { Data = new UpdateTrainingStatusResponse { TrainingId = existing.Id, Status = existing.Status }, StatusCode = StatusCodes.Status200OK, Message = "Training status updated.", Success = true };
        }
    }

    public sealed class DeleteTrainingHandler : IRequestHandler<DeleteTrainingRequest, BaseResponse<DeleteTrainingResponse>>
    {
        private readonly ITrainingRepository _repo;
        public DeleteTrainingHandler(ITrainingRepository repo) { _repo = repo; }

        public async Task<BaseResponse<DeleteTrainingResponse>> Handle(DeleteTrainingRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _repo.GetTrainingAsync(new GetAllTrainingsRequest { RequestParam = new GetAllTrainingsDto { TrainingId = request.RequestParam.TrainingId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "Training"));
            await _repo.DeleteItemAsync(existing.Id);
            return new BaseResponse<DeleteTrainingResponse> { Data = new DeleteTrainingResponse { TrainingId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Delete, "Training"), Success = true };
        }
    }
}
