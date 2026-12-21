using AutoMapper;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;

namespace ExploreBangladesh360.BLL.Mapper;

public class CompanyMarketplaceMappingProfile : Profile
{
    public CompanyMarketplaceMappingProfile()
    {
        // Company response mappings
        CreateMap<TourCompany, TourCompanyDTO>()
            .ForMember(d => d.DistrictName,
                x => x.MapFrom(s => s.District.Name));

        CreateMap<TourCompany, TourCompanyDetailsDTO>()
            .IncludeBase<TourCompany, TourCompanyDTO>();

        // Package response mapping
        CreateMap<TourPackage, TourPackageDTO>()
            .ForMember(d => d.TourCompanyName,
                x => x.MapFrom(s => s.TourCompany.CompanyName))
            .ForMember(d => d.DestinationName,
                x => x.MapFrom(s => s.Destination.Name))
            .ForMember(d => d.StartingDistrictName,
                x => x.MapFrom(s => s.StartingDistrict.Name))
            .ForMember(d => d.EffectivePrice,
                x => x.MapFrom(s => s.DiscountPrice ?? s.PricePerPerson))
            .ForMember(d => d.CoverImageUrl,
                x => x.MapFrom(s => s.PackageMedia
                    .Where(m => m.IsCover)
                    .Select(m => m.MediaUrl)
                    .FirstOrDefault()));

        // Booking response mapping
        CreateMap<PackageBooking, PackageBookingDTO>()
            .ForMember(d => d.PackageTitle,
                x => x.MapFrom(s => s.TourPackage.Title))
            .ForMember(d => d.StartDate,
                x => x.MapFrom(s => s.PackageDeparture.StartDate))
            .ForMember(d => d.EndDate,
                x => x.MapFrom(s => s.PackageDeparture.EndDate));

        // Departure response mapping
        CreateMap<PackageDeparture, PackageDepartureDTO>()
            .ForMember(d => d.ConfirmedTravelerCount,
                x => x.MapFrom(s => s.PackageBookings
                    .Where(b => b.Status == BookingStatus.Confirmed)
                    .Sum(b => b.TravelerCount)))
            .ForMember(d => d.AvailableSeats,
                x => x.MapFrom(s => s.TotalSeats - s.PackageBookings
                    .Where(b => b.Status == BookingStatus.Confirmed)
                    .Sum(b => b.TravelerCount)))
            .ForMember(d => d.EffectivePrice,
                x => x.MapFrom(s => s.PriceOverride
                    ?? s.TourPackage.DiscountPrice
                    ?? s.TourPackage.PricePerPerson));

        // Supporting response mappings
        CreateMap<PackageItinerary, PackageItineraryDTO>()
            .ForMember(d => d.DestinationName,
                x => x.MapFrom(s => s.Destination == null
                    ? null : s.Destination.Name));

        CreateMap<PackageMedia, PackageMediaDTO>();

        // Company request mappings
        CreateMap<CreateTourCompanyDTO, TourCompany>(MemberList.None)
            .ForMember(d => d.Id, x => x.Ignore())
            .ForMember(d => d.OwnerUserId, x => x.Ignore())
            .ForMember(d => d.VerificationStatus, x => x.Ignore())
            .ForMember(d => d.VerifiedAt, x => x.Ignore())
            .ForMember(d => d.VerifiedByUserId, x => x.Ignore())
            .ForMember(d => d.RejectionReason, x => x.Ignore())
            .ForMember(d => d.IsActive, x => x.Ignore())
            .ForMember(d => d.CreatedAt, x => x.Ignore())
            .ForMember(d => d.UpdatedAt, x => x.Ignore());

        CreateMap<UpdateTourCompanyDTO, TourCompany>(MemberList.None)
            .IncludeBase<CreateTourCompanyDTO, TourCompany>();

        // Package request mappings
        CreateMap<UpdateTourPackageDTO, TourPackage>(MemberList.None)
            .ForMember(d => d.Id, x => x.Ignore())
            .ForMember(d => d.TourCompanyId, x => x.Ignore())
            .ForMember(d => d.IsPublished, x => x.Ignore())
            .ForMember(d => d.IsFeatured, x => x.Ignore())
            .ForMember(d => d.IsActive, x => x.Ignore())
            .ForMember(d => d.CreatedAt, x => x.Ignore())
            .ForMember(d => d.UpdatedAt, x => x.Ignore());

        CreateMap<CreateTourPackageDTO, TourPackage>(MemberList.None)
            .IncludeBase<UpdateTourPackageDTO, TourPackage>()
            .ForMember(d => d.TourCompanyId, x => x.Ignore());

        // Departure request mappings
        CreateMap<CreatePackageDepartureDTO, PackageDeparture>(MemberList.None)
            .ForMember(d => d.Id, x => x.Ignore())
            .ForMember(d => d.TourPackageId, x => x.Ignore())
            .ForMember(d => d.Status, x => x.Ignore())
            .ForMember(d => d.CreatedAt, x => x.Ignore())
            .ForMember(d => d.UpdatedAt, x => x.Ignore());

        CreateMap<UpdatePackageDepartureDTO, PackageDeparture>(MemberList.None)
            .IncludeBase<CreatePackageDepartureDTO, PackageDeparture>();

        // Itinerary request mappings
        CreateMap<CreatePackageItineraryDTO, PackageItinerary>(MemberList.None)
            .ForMember(d => d.Id, x => x.Ignore())
            .ForMember(d => d.TourPackageId, x => x.Ignore());

        CreateMap<UpdatePackageItineraryDTO, PackageItinerary>(MemberList.None)
            .IncludeBase<CreatePackageItineraryDTO, PackageItinerary>();

        // Media request mapping
        CreateMap<CreatePackageMediaDTO, PackageMedia>(MemberList.None)
            .ForMember(d => d.Id, x => x.Ignore())
            .ForMember(d => d.TourPackageId, x => x.Ignore())
            .ForMember(d => d.IsCover, x => x.Ignore())
            .ForMember(d => d.CreatedAt, x => x.Ignore());
    }
}
