using AutoMapper;
using ExpenseFeature.Domain;

namespace ExpenseFeature.Application.DTO
{
    public class CreateExpenseMapper : Profile
    {
        public CreateExpenseMapper()
        {
            CreateMap<CreateExpenseDto, ExpenseClaim>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Pending"))
                .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.Currency) ? "INR" : src.Currency))
                .ForMember(dest => dest.SubmittedOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class UpdateExpenseMapper : Profile
    {
        public UpdateExpenseMapper()
        {
            CreateMap<UpdateExpenseDto, ExpenseClaim>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ExpenseId))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public sealed class GetAllExpensesMapper : Profile
    {
        public GetAllExpensesMapper()
        {
            CreateMap<ExpenseClaim, GetAllExpensesItem>()
                .ForMember(dest => dest.ExpenseId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
