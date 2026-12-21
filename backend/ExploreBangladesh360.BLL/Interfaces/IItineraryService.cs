using ExploreBangladesh360.BLL.DTOs.TourPlanner;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IItineraryService
{
    Task<ItineraryActivityDTO?> CreateAsync(
        int tourPlanId,
        string userId,
        CreateItineraryActivityDTO dto);

    Task<List<ItineraryActivityDTO>?> GetAllAsync(
        int tourPlanId,
        string userId);

    Task<ItineraryActivityDTO?> UpdateAsync(
        int id,
        string userId,
        UpdateItineraryActivityDTO dto);

    Task<bool> DeleteAsync(
        int id,
        string userId);

    Task<ItineraryActivityDTO?> SetCompletionAsync(
        int id,
        string userId,
        bool isCompleted);
}