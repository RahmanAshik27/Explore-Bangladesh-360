using AutoMapper;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.DAL.Model;

namespace ExploreBangladesh360.BLL.Mapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Division, DivisionDTO>();

        CreateMap<DivisionRequestDTO, Division>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Districts, opt => opt.Ignore());

        CreateMap<District, DistrictDTO>();

        CreateMap<DistrictRequestDTO, District>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Division, opt => opt.Ignore())
            .ForMember(d => d.Destinations, opt => opt.Ignore());

        CreateMap<DestinationCategory, DestinationCategoryDTO>();

        CreateMap<DestinationCategoryRequestDTO, DestinationCategory>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Destinations, opt => opt.Ignore());

        CreateMap<Destination, DestinationListDTO>()
            .ForMember(d => d.DivisionId,
                opt => opt.MapFrom(s => s.District.DivisionId))
            .ForMember(d => d.DivisionName,
                opt => opt.MapFrom(s => s.District.Division.Name))
            .ForMember(d => d.DistrictName,
                opt => opt.MapFrom(s => s.District.Name))
            .ForMember(d => d.CategoryName,
                opt => opt.MapFrom(s => s.Category.Name))
            .ForMember(d => d.CoverImageUrl,
                opt => opt.MapFrom(s => s.Media
                    .Where(m => m.IsCover)
                    .Select(m => m.MediaUrl)
                    .FirstOrDefault()));

        CreateMap<Destination, DestinationDTO>()
            .IncludeBase<Destination, DestinationListDTO>();

        CreateMap<DestinationRequestDTO, Destination>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.IsPublished, opt => opt.Ignore())
            .ForMember(d => d.District, opt => opt.Ignore())
            .ForMember(d => d.Category, opt => opt.Ignore())
            .ForMember(d => d.Media, opt => opt.Ignore());

        CreateMap<DestinationMedia, DestinationMediaDTO>();

        CreateMap<DestinationMediaRequestDTO, DestinationMedia>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.DestinationId, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.Destination, opt => opt.Ignore());
    }
}