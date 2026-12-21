using AutoMapper;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.TourPlanner;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.BLL.Services;

public class ItineraryService : IItineraryService
{
    private readonly IGenericRepository<ItineraryActivity> _activities;
    private readonly IGenericRepository<TourPlan> _tourPlans;
    private readonly IGenericRepository<Destination> _destinations;
    private readonly IGenericRepository<TransportRoute> _routes;
    private readonly IGenericRepository<BudgetItem> _budgetItems;
    private readonly IMapper _mapper;

    public ItineraryService(
        IGenericRepository<ItineraryActivity> activities,
        IGenericRepository<TourPlan> tourPlans,
        IGenericRepository<Destination> destinations,
        IGenericRepository<TransportRoute> routes,
        IGenericRepository<BudgetItem> budgetItems,
        IMapper mapper)
    {
        _activities = activities;
        _tourPlans = tourPlans;
        _destinations = destinations;
        _routes = routes;
        _budgetItems = budgetItems;
        _mapper = mapper;
    }

    public async Task<ItineraryActivityDTO?> CreateAsync(
        int tourPlanId,
        string userId,
        CreateItineraryActivityDTO dto)
    {
        var plan = await GetOwnedPlanAsync(tourPlanId, userId);

        if (plan == null)
            return null;

        EnsureEditable(plan);

        await ValidateAsync(dto, plan);

        var activity = _mapper.Map<ItineraryActivity>(dto);

        activity.TourPlanId = tourPlanId;
        activity.Title = dto.Title.Trim();
        activity.IsCompleted = false;

        await _activities.AddAsync(activity);
        await _activities.SaveChangesAsync();

        return await GetActivityAsync(activity.Id, userId);
    }

    public async Task<List<ItineraryActivityDTO>?> GetAllAsync(
        int tourPlanId,
        string userId)
    {
        if (!await _tourPlans.ExistsAsync(t =>
            t.Id == tourPlanId && t.UserId == userId))
        {
            return null;
        }

        var activities = await _activities.Query()
            .AsNoTracking()
            .Include(a => a.Destination)
            .Where(a => a.TourPlanId == tourPlanId)
            .OrderBy(a => a.DayNumber)
            .ThenBy(a => a.SortOrder)
            .ThenBy(a => a.Id)
            .ToListAsync();

        return _mapper.Map<List<ItineraryActivityDTO>>(activities);
    }

    public async Task<ItineraryActivityDTO?> UpdateAsync(
        int id,
        string userId,
        UpdateItineraryActivityDTO dto)
    {
        var activity = await _activities.Query()
            .FirstOrDefaultAsync(a =>
                a.Id == id && a.TourPlan.UserId == userId);

        if (activity == null)
            return null;

        var plan = await GetOwnedPlanAsync(
            activity.TourPlanId, userId);

        if (plan == null)
            return null;

        EnsureEditable(plan);

        await ValidateAsync(
            dto, plan, activity.TransportRouteId);

        _mapper.Map(dto, activity);

        activity.Title = dto.Title.Trim();

        _activities.Update(activity);
        await _activities.SaveChangesAsync();

        return await GetActivityAsync(id, userId);
    }

    public async Task<bool> DeleteAsync(
        int id,
        string userId)
    {
        var activity = await _activities.Query()
            .FirstOrDefaultAsync(a =>
                a.Id == id && a.TourPlan.UserId == userId);

        if (activity == null)
            return false;

        var plan = await GetOwnedPlanAsync(
            activity.TourPlanId, userId);

        if (plan == null)
            return false;

        EnsureEditable(plan);

        if (activity.IsCompleted)
        {
            throw new ConflictException(
                "Completed activities cannot be deleted.");
        }

        if (await _budgetItems.ExistsAsync(b =>
            b.ItineraryActivityId == id))
        {
            throw new ConflictException(
                "Activity contains linked budget items.");
        }

        _activities.Delete(activity);
        await _activities.SaveChangesAsync();

        return true;
    }

    public async Task<ItineraryActivityDTO?> SetCompletionAsync(
        int id,
        string userId,
        bool isCompleted)
    {
        var activity = await _activities.Query()
            .FirstOrDefaultAsync(a =>
                a.Id == id && a.TourPlan.UserId == userId);

        if (activity == null)
            return null;

        var plan = await GetOwnedPlanAsync(
            activity.TourPlanId, userId);

        if (plan == null)
            return null;

        EnsureEditable(plan);

        activity.IsCompleted = isCompleted;

        _activities.Update(activity);
        await _activities.SaveChangesAsync();

        return await GetActivityAsync(id, userId);
    }

    private async Task<TourPlan?> GetOwnedPlanAsync(
        int tourPlanId,
        string userId)
    {
        return await _tourPlans.Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(t =>
                t.Id == tourPlanId && t.UserId == userId);
    }

    private async Task<ItineraryActivityDTO?> GetActivityAsync(
        int id,
        string userId)
    {
        var activity = await _activities.Query()
            .AsNoTracking()
            .Include(a => a.Destination)
            .FirstOrDefaultAsync(a =>
                a.Id == id && a.TourPlan.UserId == userId);

        return activity == null
            ? null
            : _mapper.Map<ItineraryActivityDTO>(activity);
    }

    private static void EnsureEditable(TourPlan plan)
    {
        if (plan.Status == TourPlanStatus.Completed ||
            plan.Status == TourPlanStatus.Cancelled)
        {
            throw new ConflictException(
                "This tour plan cannot be modified.");
        }
    }

    private async Task ValidateAsync(
        CreateItineraryActivityDTO dto,
        TourPlan plan,
        int? existingRouteId = null)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");

        if (dto.DayNumber < 1 ||
            dto.DayNumber > plan.TotalDays)
        {
            throw new ArgumentException(
                "Day number must be within the tour duration.");
        }

        if (dto.StartTime.HasValue &&
            dto.EndTime.HasValue &&
            dto.EndTime.Value < dto.StartTime.Value)
        {
            throw new ArgumentException(
                "End time cannot precede start time.");
        }

        if (dto.SortOrder < 0)
            throw new ArgumentException(
                "Sort order cannot be negative.");

        if (!Enum.IsDefined(dto.ActivityType))
            throw new ArgumentException(
                "Invalid activity type.");

        if (dto.DestinationId.HasValue &&
            !await _destinations.ExistsAsync(d =>
                d.Id == dto.DestinationId.Value))
        {
            throw new ArgumentException(
                "Destination not found.");
        }

        if (dto.TransportRouteId.HasValue &&
            dto.TransportRouteId != existingRouteId &&
            !await _routes.ExistsAsync(r =>
                r.Id == dto.TransportRouteId.Value &&
                r.IsActive))
        {
            throw new ArgumentException(
                "Active transport route not found.");
        }
    }
}