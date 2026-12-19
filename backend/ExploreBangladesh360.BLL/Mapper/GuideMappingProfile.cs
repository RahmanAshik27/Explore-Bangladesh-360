
using AutoMapper;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.DAL.Model;

namespace ExploreBangladesh360.BLL.Mapper;

public class GuideMappingProfile : Profile
{
    public GuideMappingProfile()
    {
        // Guide Profile -> Public Response DTO
        CreateMap<GuideProfile, GuideProfileResponseDTO>()
            .ForMember(
                dest => dest.GuideName,
                opt => opt.MapFrom(src => src.User.FullName))
            .ForMember(
                dest => dest.ProfileImageUrl,
                opt => opt.MapFrom(src => src.User.ProfileImageUrl));

        // Guide Application -> Response DTO
        CreateMap<GuideApplication, GuideApplicationResponseDTO>();

        // Guide Booking -> Response DTO
        CreateMap<GuideBooking, GuideBookingResponseDTO>();
    }
}
