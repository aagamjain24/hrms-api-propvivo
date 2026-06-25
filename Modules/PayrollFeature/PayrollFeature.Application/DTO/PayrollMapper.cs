using AutoMapper;
using PayrollFeature.Domain;

namespace PayrollFeature.Application.DTO
{
    public class CreatePayrollMapper : Profile
    {
        public CreatePayrollMapper()
        {
            CreateMap<CreatePayrollDto, PayrollRecord>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(_ => "Pending"))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class UpdatePayrollMapper : Profile
    {
        public UpdatePayrollMapper()
        {
            CreateMap<UpdatePayrollDto, PayrollRecord>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PayrollId))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public sealed class GetAllPayrollsMapper : Profile
    {
        public GetAllPayrollsMapper()
        {
            CreateMap<PayrollRecord, GetAllPayrollsItem>()
                .ForMember(dest => dest.PayrollId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
