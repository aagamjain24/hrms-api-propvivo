using AutoMapper;
using DocumentFeature.Domain;

namespace DocumentFeature.Application.DTO
{
    public class CreateDocumentMapper : Profile
    {
        public CreateDocumentMapper()
        {
            CreateMap<CreateDocumentDto, EmployeeDocument>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Active"))
                .ForMember(dest => dest.UploadedOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public class UpdateDocumentMapper : Profile
    {
        public UpdateDocumentMapper()
        {
            CreateMap<UpdateDocumentDto, EmployeeDocument>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DocumentId))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }

    public sealed class GetAllDocumentsMapper : Profile
    {
        public GetAllDocumentsMapper()
        {
            CreateMap<EmployeeDocument, GetAllDocumentsItem>()
                .ForMember(dest => dest.DocumentId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
