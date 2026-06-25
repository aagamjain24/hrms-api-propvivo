using AutoMapper;
using PerformanceFeature.Domain;

namespace PerformanceFeature.Application.DTO
{
    public class CreateGoalMapper : Profile
    {
        public CreateGoalMapper()
        {
            CreateMap<CreateGoalDto, PerformanceGoal>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Not Started"))
                .ForMember(dest => dest.CompletionPercentage, opt => opt.MapFrom(_ => (decimal?)0))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class UpdateGoalMapper : Profile
    {
        public UpdateGoalMapper()
        {
            CreateMap<UpdateGoalDto, PerformanceGoal>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.GoalId))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public sealed class GetAllGoalsMapper : Profile
    {
        public GetAllGoalsMapper()
        {
            CreateMap<PerformanceGoal, GetAllGoalsItem>()
                .ForMember(dest => dest.GoalId, opt => opt.MapFrom(src => src.Id));
        }
    }

    public class CreateReviewMapper : Profile
    {
        public CreateReviewMapper()
        {
            CreateMap<CreateReviewDto, PerformanceReview>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Draft"))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class UpdateReviewMapper : Profile
    {
        public UpdateReviewMapper()
        {
            CreateMap<UpdateReviewDto, PerformanceReview>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ReviewId))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public sealed class GetAllReviewsMapper : Profile
    {
        public GetAllReviewsMapper()
        {
            CreateMap<PerformanceReview, GetAllReviewsItem>()
                .ForMember(dest => dest.ReviewId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
