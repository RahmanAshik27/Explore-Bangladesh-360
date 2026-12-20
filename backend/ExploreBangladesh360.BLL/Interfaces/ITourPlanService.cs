using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.TourPlanner;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface ITourPlanService
{
    Task<TourPlanDTO> CreateAsync(
        string userId,
        CreateTourPlanDTO dto);

    Task<PagedResult<TourPlanDTO>> GetAllAsync(
        string userId,
        TourPlanFilterDTO filter);

    Task<TourPlanDTO?> GetByIdAsync(
        int id,
        string userId);

    Task<TourPlanDTO?> UpdateAsync(
        int id,
        string userId,
        UpdateTourPlanDTO dto);

    Task<bool> DeleteAsync(
        int id,
        string userId);

    Task<TourPlanDTO?> UpdateStatusAsync(
        int id,
        string userId,
        TourPlanStatus status);
}