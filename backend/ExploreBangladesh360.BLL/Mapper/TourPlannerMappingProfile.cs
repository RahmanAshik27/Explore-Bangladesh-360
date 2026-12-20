using AutoMapper;
using ExploreBangladesh360.BLL.DTOs.TourPlanner;
using ExploreBangladesh360.DAL.Model;

namespace ExploreBangladesh360.BLL.Mapper;

public class TourPlannerMappingProfile : Profile
{
    public TourPlannerMappingProfile()
    {
        // TourPlan
        CreateMap<TourPlan, TourPlanDTO>()
            .ForMember(d => d.DestinationName,
                o => o.MapFrom(s => s.Destination.Name))
            .ForMember(d => d.StartingDistrictName,
                o => o.MapFrom(s => s.StartingDistrict.Name));

        CreateMap<CreateTourPlanDTO, TourPlan>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.UserId, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Destination, o => o.Ignore())
            .ForMember(d => d.StartingDistrict, o => o.Ignore())
            .ForMember(d => d.ItineraryActivities, o => o.Ignore())
            .ForMember(d => d.BudgetItems, o => o.Ignore());

        CreateMap<UpdateTourPlanDTO, TourPlan>()
            .IncludeBase<CreateTourPlanDTO, TourPlan>();

        // ItineraryActivity
        CreateMap<ItineraryActivity, ItineraryActivityDTO>()
            .ForMember(d => d.DestinationName,
                o => o.MapFrom(s => s.Destination != null
                    ? s.Destination.Name : null));

        CreateMap<CreateItineraryActivityDTO, ItineraryActivity>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.TourPlanId, o => o.Ignore())
            .ForMember(d => d.IsCompleted, o => o.Ignore())
            .ForMember(d => d.TourPlan, o => o.Ignore())
            .ForMember(d => d.Destination, o => o.Ignore())
            .ForMember(d => d.TransportRoute, o => o.Ignore())
            .ForMember(d => d.BudgetItems, o => o.Ignore());

        CreateMap<UpdateItineraryActivityDTO, ItineraryActivity>()
            .IncludeBase<CreateItineraryActivityDTO, ItineraryActivity>()
            .ForMember(d => d.IsCompleted,
                o => o.MapFrom(s => s.IsCompleted));

        // TransportRoute
        CreateMap<TransportRoute, TransportRouteDTO>()
            .ForMember(d => d.FromDistrictName,
                o => o.MapFrom(s => s.FromDistrict.Name))
            .ForMember(d => d.ToDistrictName,
                o => o.MapFrom(s => s.ToDistrict.Name))
            .ForMember(d => d.DestinationName,
                o => o.MapFrom(s => s.Destination != null
                    ? s.Destination.Name : null));

        CreateMap<CreateTransportRouteDTO, TransportRoute>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.FromDistrict, o => o.Ignore())
            .ForMember(d => d.ToDistrict, o => o.Ignore())
            .ForMember(d => d.Destination, o => o.Ignore())
            .ForMember(d => d.ItineraryActivities, o => o.Ignore());

        CreateMap<UpdateTransportRouteDTO, TransportRoute>()
            .IncludeBase<CreateTransportRouteDTO, TransportRoute>();

        // BudgetItem
        CreateMap<BudgetItem, BudgetItemDTO>()
            .ForMember(d => d.ItineraryActivityTitle,
                o => o.MapFrom(s => s.ItineraryActivity != null
                    ? s.ItineraryActivity.Title : null));

        CreateMap<CreateBudgetItemDTO, BudgetItem>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.TourPlanId, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.TourPlan, o => o.Ignore())
            .ForMember(d => d.ItineraryActivity, o => o.Ignore());

        CreateMap<UpdateBudgetItemDTO, BudgetItem>()
            .IncludeBase<CreateBudgetItemDTO, BudgetItem>();
    }
}