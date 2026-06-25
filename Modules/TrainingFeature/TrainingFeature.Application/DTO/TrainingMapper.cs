using AutoMapper;
using TrainingFeature.Domain;

namespace TrainingFeature.Application.DTO
{
    public class CreateTrainingMapper : Profile
    {
        public CreateTrainingMapper()
        {
            CreateMap<CreateTrainingDto, TrainingRecord>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Enrolled"))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class UpdateTrainingMapper : Profile
    {
        public UpdateTrainingMapper()
        {
            CreateMap<UpdateTrainingDto, TrainingRecord>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TrainingId))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public sealed class GetAllTrainingsMapper : Profile
    {
        public GetAllTrainingsMapper()
        {
            CreateMap<TrainingRecord, GetAllTrainingsItem>()
                .ForMember(dest => dest.TrainingId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
