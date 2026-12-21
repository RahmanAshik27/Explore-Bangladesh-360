using AutoMapper;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.TourPlanner;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.BLL.Services;

public class BudgetService : IBudgetService
{
    private readonly IGenericRepository<BudgetItem> _budgetItems;
    private readonly IGenericRepository<TourPlan> _tourPlans;
    private readonly IGenericRepository<ItineraryActivity> _activities;
    private readonly IMapper _mapper;

    public BudgetService(
        IGenericRepository<BudgetItem> budgetItems,
        IGenericRepository<TourPlan> tourPlans,
        IGenericRepository<ItineraryActivity> activities,
        IMapper mapper)
    {
        _budgetItems = budgetItems;
        _tourPlans = tourPlans;
        _activities = activities;
        _mapper = mapper;
    }

    // Create budget item
    public async Task<BudgetItemDTO?> CreateAsync(
        int tourPlanId,
        string userId,
        CreateBudgetItemDTO dto)
    {
        var plan = await GetOwnedPlanAsync(tourPlanId, userId);

        if (plan == null)
            return null;

        EnsureEditable(plan);

        await ValidateAsync(dto, tourPlanId);

        var item = _mapper.Map<BudgetItem>(dto);

        item.TourPlanId = tourPlanId;
        item.Title = dto.Title.Trim();
        item.CreatedAt = DateTime.UtcNow;

        await _budgetItems.AddAsync(item);
        await _budgetItems.SaveChangesAsync();

        return await GetItemAsync(item.Id, userId);
    }

    // Get all budget items
    public async Task<List<BudgetItemDTO>?> GetAllAsync(
        int tourPlanId,
        string userId)
    {
        var plan = await GetOwnedPlanAsync(tourPlanId, userId);

        if (plan == null)
            return null;

        var items = await _budgetItems.Query()
            .AsNoTracking()
            .Include(b => b.ItineraryActivity)
            .Where(b => b.TourPlanId == tourPlanId)
            .OrderBy(b => b.Category)
            .ThenBy(b => b.Id)
            .ToListAsync();

        return _mapper.Map<List<BudgetItemDTO>>(items);
    }

    // Calculate budget summary
    public async Task<BudgetSummaryDTO?> GetSummaryAsync(
        int tourPlanId,
        string userId)
    {
        var plan = await GetOwnedPlanAsync(tourPlanId, userId);

        if (plan == null)
            return null;

        var items = await _budgetItems.Query()
            .AsNoTracking()
            .Where(b => b.TourPlanId == tourPlanId)
            .Select(b => new
            {
                b.Quantity,
                b.EstimatedUnitCost,
                b.ActualTotalCost
            })
            .ToListAsync();

        var totalEstimated = items.Sum(
            b => b.Quantity * b.EstimatedUnitCost);

        var totalActual = items.Sum(
            b => b.ActualTotalCost ?? 0m);

        var recordedCount = items.Count(
            b => b.ActualTotalCost.HasValue);

        return new BudgetSummaryDTO
        {
            TourPlanId = tourPlanId,

            BudgetLimit = plan.BudgetLimit,

            TotalEstimatedBudget = totalEstimated,

            TotalRecordedActualCost = totalActual,

            RemainingEstimatedBudget =
                plan.BudgetLimit.HasValue
                    ? plan.BudgetLimit.Value - totalEstimated
                    : null,

            TotalItems = items.Count,

            RecordedExpenseCount = recordedCount,

            UnrecordedExpenseCount =
                items.Count - recordedCount,

            IsOverBudget =
                plan.BudgetLimit.HasValue
                    ? totalEstimated > plan.BudgetLimit.Value
                    : null,

            Currency = "BDT"
        };
    }

    // Update budget item
    public async Task<BudgetItemDTO?> UpdateAsync(
        int id,
        string userId,
        UpdateBudgetItemDTO dto)
    {
        var item = await _budgetItems.Query()
            .FirstOrDefaultAsync(b =>
                b.Id == id &&
                b.TourPlan.UserId == userId);

        if (item == null)
            return null;

        var plan = await GetOwnedPlanAsync(
            item.TourPlanId, userId);

        if (plan == null)
            return null;

        EnsureEditable(plan);

        await ValidateAsync(dto, item.TourPlanId);

        _mapper.Map(dto, item);

        item.Title = dto.Title.Trim();
        item.UpdatedAt = DateTime.UtcNow;

        _budgetItems.Update(item);

        await _budgetItems.SaveChangesAsync();

        return await GetItemAsync(id, userId);
    }

    // Delete budget item
    public async Task<bool> DeleteAsync(
        int id,
        string userId)
    {
        var item = await _budgetItems.Query()
            .FirstOrDefaultAsync(b =>
                b.Id == id &&
                b.TourPlan.UserId == userId);

        if (item == null)
            return false;

        var plan = await GetOwnedPlanAsync(
            item.TourPlanId, userId);

        if (plan == null)
            return false;

        EnsureEditable(plan);

        _budgetItems.Delete(item);

        await _budgetItems.SaveChangesAsync();

        return true;
    }

    private async Task<TourPlan?> GetOwnedPlanAsync(
        int tourPlanId,
        string userId)
    {
        return await _tourPlans.Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(t =>
                t.Id == tourPlanId &&
                t.UserId == userId);
    }

    private async Task<BudgetItemDTO?> GetItemAsync(
        int id,
        string userId)
    {
        var item = await _budgetItems.Query()
            .AsNoTracking()
            .Include(b => b.ItineraryActivity)
            .FirstOrDefaultAsync(b =>
                b.Id == id &&
                b.TourPlan.UserId == userId);

        return item == null
            ? null
            : _mapper.Map<BudgetItemDTO>(item);
    }

    private static void EnsureEditable(TourPlan plan)
    {
        if (plan.Status == TourPlanStatus.Completed ||
            plan.Status == TourPlanStatus.Cancelled)
        {
            throw new ConflictException(
                "Completed or cancelled tour plans cannot be modified.");
        }
    }

    private async Task ValidateAsync(
        CreateBudgetItemDTO dto,
        int tourPlanId)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");

        if (!Enum.IsDefined(dto.Category))
            throw new ArgumentException("Invalid budget category.");

        if (dto.Quantity < 1)
            throw new ArgumentException(
                "Quantity must be greater than zero.");

        const decimal maxCost = 9999999999999999.99m;

        if (dto.EstimatedUnitCost < 0 ||
            dto.EstimatedUnitCost > maxCost)
        {
            throw new ArgumentException(
                "Invalid estimated unit cost.");
        }

        if (dto.ActualTotalCost.HasValue &&
            (dto.ActualTotalCost.Value < 0 ||
             dto.ActualTotalCost.Value > maxCost))
        {
            throw new ArgumentException(
                "Invalid actual total cost.");
        }

        if (dto.EstimatedUnitCost !=
            decimal.Round(dto.EstimatedUnitCost, 2) ||
            (dto.ActualTotalCost.HasValue &&
             dto.ActualTotalCost.Value !=
             decimal.Round(dto.ActualTotalCost.Value, 2)))
        {
            throw new ArgumentException(
                "Cost cannot contain more than two decimal places.");
        }

        if (dto.ItineraryActivityId.HasValue)
        {
            var activityExists = await _activities.ExistsAsync(a =>
                a.Id == dto.ItineraryActivityId.Value &&
                a.TourPlanId == tourPlanId);

            if (!activityExists)
            {
                throw new ArgumentException(
                    "Activity does not belong to this tour plan.");
            }
        }
    }
}