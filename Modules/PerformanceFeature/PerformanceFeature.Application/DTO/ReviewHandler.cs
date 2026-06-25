using AutoMapper;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using PerformanceFeature.Application.Repository;
using PerformanceFeature.Domain;

namespace PerformanceFeature.Application.DTO
{
    public class CreateReviewHandler : IRequestHandler<CreateReviewRequest, BaseResponse<CreateReviewResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IReviewRepository _reviewRepository;
        public CreateReviewHandler(IMapper mapper, IReviewRepository reviewRepository) { _mapper = mapper; _reviewRepository = reviewRepository; }

        public async Task<BaseResponse<CreateReviewResponse>> Handle(CreateReviewRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var review = _mapper.Map<PerformanceReview>(request.RequestParam);
            review = await _reviewRepository.AddItemAsync(review);
            return new BaseResponse<CreateReviewResponse> { Data = new CreateReviewResponse { ReviewId = review?.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Insert, "PerformanceReview"), Success = true };
        }
    }

    public sealed class GetAllReviewsHandler : IRequestHandler<GetAllReviewsRequest, BaseResponsePagination<GetAllReviewsResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IReviewRepository _reviewRepository;
        public GetAllReviewsHandler(IReviewRepository reviewRepository, IMapper mapper) { _mapper = mapper; _reviewRepository = reviewRepository; }

        public async Task<BaseResponsePagination<GetAllReviewsResponse>> Handle(GetAllReviewsRequest request, CancellationToken cancellationToken)
        {
            if (request == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var response = new BaseResponsePagination<GetAllReviewsResponse>();
            (var reviews, int count) = await _reviewRepository.GetAllReviewsWithCountAsync(request);
            if (reviews != null && reviews.Any())
            {
                var data = _mapper.Map<IReadOnlyList<PerformanceReview>, IReadOnlyList<GetAllReviewsItem>>(reviews.ToList());
                response.Data = new GetAllReviewsResponse { Reviews = data.ToList() };
                if (request.PageCriteria != null && request.PageCriteria.EnablePage)
                    response.Meta = new Meta { Skip = request.PageCriteria.Skip, Take = request.PageCriteria.PageSize, TotalCount = count };
            }
            response.Success = true; response.StatusCode = StatusCodes.Status200OK;
            return response;
        }
    }

    public sealed class UpdateReviewHandler : IRequestHandler<UpdateReviewRequest, BaseResponse<UpdateReviewResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IReviewRepository _reviewRepository;
        public UpdateReviewHandler(IMapper mapper, IReviewRepository reviewRepository) { _mapper = mapper; _reviewRepository = reviewRepository; }

        public async Task<BaseResponse<UpdateReviewResponse>> Handle(UpdateReviewRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _reviewRepository.GetReviewAsync(new GetAllReviewsRequest { RequestParam = new GetAllReviewsDto { ReviewId = request.RequestParam.ReviewId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "PerformanceReview"));
            var review = _mapper.Map<PerformanceReview>(request.RequestParam);
            review.UserContext = existing.UserContext; review.CreatedOn = existing.CreatedOn;
            review.CreatedByUserId = existing.CreatedByUserId; review.CreatedByUserName = existing.CreatedByUserName;
            review.AcknowledgedOn = existing.AcknowledgedOn;
            await _reviewRepository.UpdateItemAsync(existing.Id, review);
            return new BaseResponse<UpdateReviewResponse> { Data = new UpdateReviewResponse { ReviewId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Update, "PerformanceReview"), Success = true };
        }
    }

    public sealed class AcknowledgeReviewHandler : IRequestHandler<AcknowledgeReviewRequest, BaseResponse<AcknowledgeReviewResponse>>
    {
        private readonly IReviewRepository _reviewRepository;
        public AcknowledgeReviewHandler(IReviewRepository reviewRepository) { _reviewRepository = reviewRepository; }

        public async Task<BaseResponse<AcknowledgeReviewResponse>> Handle(AcknowledgeReviewRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _reviewRepository.GetReviewAsync(new GetAllReviewsRequest { RequestParam = new GetAllReviewsDto { ReviewId = request.RequestParam.ReviewId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "PerformanceReview"));
            existing.Status = "Acknowledged"; existing.AcknowledgedOn = DateTime.UtcNow; existing.ModifiedOn = DateTime.UtcNow;
            await _reviewRepository.UpdateItemAsync(existing.Id, existing);
            return new BaseResponse<AcknowledgeReviewResponse> { Data = new AcknowledgeReviewResponse { ReviewId = existing.Id, Status = "Acknowledged" }, StatusCode = StatusCodes.Status200OK, Message = "Review acknowledged.", Success = true };
        }
    }

    public sealed class DeleteReviewHandler : IRequestHandler<DeleteReviewRequest, BaseResponse<DeleteReviewResponse>>
    {
        private readonly IReviewRepository _reviewRepository;
        public DeleteReviewHandler(IReviewRepository reviewRepository) { _reviewRepository = reviewRepository; }

        public async Task<BaseResponse<DeleteReviewResponse>> Handle(DeleteReviewRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null) throw new BadRequestException(string.Format(Messaging.InvalidRequest));
            var existing = await _reviewRepository.GetReviewAsync(new GetAllReviewsRequest { RequestParam = new GetAllReviewsDto { ReviewId = request.RequestParam.ReviewId } });
            if (existing == null) throw new NotFoundException(string.Format(Messaging.NotFound, "PerformanceReview"));
            await _reviewRepository.DeleteItemAsync(existing.Id);
            return new BaseResponse<DeleteReviewResponse> { Data = new DeleteReviewResponse { ReviewId = existing.Id }, StatusCode = StatusCodes.Status200OK, Message = string.Format(Messaging.Delete, "PerformanceReview"), Success = true };
        }
    }
}
