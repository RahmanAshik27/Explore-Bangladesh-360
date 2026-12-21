using ExploreBangladesh360.BLL.DTOs.TourPlanner;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IBudgetService
{
    Task<BudgetItemDTO?> CreateAsync(
        int tourPlanId,
        string userId,
        CreateBudgetItemDTO dto);

    Task<List<BudgetItemDTO>?> GetAllAsync(
        int tourPlanId,
        string userId);

    Task<BudgetSummaryDTO?> GetSummaryAsync(
        int tourPlanId,
        string userId);

    Task<BudgetItemDTO?> UpdateAsync(
        int id,
        string userId,
        UpdateBudgetItemDTO dto);

    Task<bool> DeleteAsync(
        int id,
        string userId);
}