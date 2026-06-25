using AutoMapper;
using RecruitmentFeature.Domain;

namespace RecruitmentFeature.Application.DTO
{
    public class CreateJobPostingMapper : Profile
    {
        public CreateJobPostingMapper()
        {
            CreateMap<CreateJobPostingDto, JobPosting>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Open"))
                .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.Currency) ? "INR" : src.Currency))
                .ForMember(dest => dest.PostedOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class UpdateJobPostingMapper : Profile
    {
        public UpdateJobPostingMapper()
        {
            CreateMap<UpdateJobPostingDto, JobPosting>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.JobPostingId))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class GetAllJobPostingsMapper : Profile
    {
        public GetAllJobPostingsMapper()
        {
            CreateMap<JobPosting, GetAllJobPostingsItem>()
                .ForMember(dest => dest.JobPostingId, opt => opt.MapFrom(src => src.Id));
        }
    }

    public class CreateJobApplicationMapper : Profile
    {
        public CreateJobApplicationMapper()
        {
            CreateMap<CreateJobApplicationDto, JobApplication>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Applied"))
                .ForMember(dest => dest.AppliedOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class UpdateJobApplicationMapper : Profile
    {
        public UpdateJobApplicationMapper()
        {
            CreateMap<UpdateJobApplicationDto, JobApplication>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ApplicationId))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class GetAllJobApplicationsMapper : Profile
    {
        public GetAllJobApplicationsMapper()
        {
            CreateMap<JobApplication, GetAllJobApplicationsItem>()
                .ForMember(dest => dest.ApplicationId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
