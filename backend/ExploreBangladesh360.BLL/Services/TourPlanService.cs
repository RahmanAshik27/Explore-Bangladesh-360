using AutoMapper;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.TourPlanner;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.BLL.Services;

public class TourPlanService : ITourPlanService
{
    private readonly IGenericRepository<TourPlan> _tourPlans;
    private readonly IGenericRepository<Destination> _destinations;
    private readonly IGenericRepository<District> _districts;
    private readonly IGenericRepository<ItineraryActivity> _activities;
    private readonly IGenericRepository<BudgetItem> _budgetItems;
    private readonly IMapper _mapper;

    public TourPlanService(
        IGenericRepository<TourPlan> tourPlans,
        IGenericRepository<Destination> destinations,
        IGenericRepository<District> districts,
        IGenericRepository<ItineraryActivity> activities,
        IGenericRepository<BudgetItem> budgetItems,
        IMapper mapper)
    {
        _tourPlans = tourPlans;
        _destinations = destinations;
        _districts = districts;
        _activities = activities;
        _budgetItems = budgetItems;
        _mapper = mapper;
    }

    public async Task<TourPlanDTO> CreateAsync(
        string userId,
        CreateTourPlanDTO dto)
    {
        await ValidateAsync(dto, true);

        var plan = _mapper.Map<TourPlan>(dto);

        plan.UserId = userId;
        plan.Title = dto.Title.Trim();
        plan.Status = TourPlanStatus.Draft;
        plan.CreatedAt = DateTime.UtcNow;

        await _tourPlans.AddAsync(plan);
        await _tourPlans.SaveChangesAsync();

        return (await GetByIdAsync(plan.Id, userId))!;
    }

    public async Task<PagedResult<TourPlanDTO>> GetAllAsync(
        string userId,
        TourPlanFilterDTO filter)
    {
        var query = _tourPlans.Query()
            .AsNoTracking()
            .Include(t => t.Destination)
            .Include(t => t.StartingDistrict)
            .Where(t => t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();

            query = query.Where(t =>
                t.Title.Contains(search) ||
                t.Destination.Name.Contains(search));
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(t =>
                t.Status == filter.Status.Value);
        }

        if (filter.DestinationId.HasValue)
        {
            query = query.Where(t =>
                t.DestinationId == filter.DestinationId.Value);
        }

        var result = await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .ToPagedResultAsync(filter);

        return new PagedResult<TourPlanDTO>
        {
            Items = _mapper.Map<List<TourPlanDTO>>(result.Items),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<TourPlanDTO?> GetByIdAsync(
        int id,
        string userId)
    {
        var plan = await _tourPlans.Query()
            .AsNoTracking()
            .Include(t => t.Destination)
            .Include(t => t.StartingDistrict)
            .FirstOrDefaultAsync(t =>
                t.Id == id && t.UserId == userId);

        return plan == null
            ? null
            : _mapper.Map<TourPlanDTO>(plan);
    }

    public async Task<TourPlanDTO?> UpdateAsync(
        int id,
        string userId,
        UpdateTourPlanDTO dto)
    {
        var plan = await _tourPlans.Query()
            .FirstOrDefaultAsync(t =>
                t.Id == id && t.UserId == userId);

        if (plan == null)
            return null;

        if (plan.Status == TourPlanStatus.Completed ||
            plan.Status == TourPlanStatus.Cancelled)
        {
            throw new ConflictException(
                "Completed or cancelled tour plans cannot be updated.");
        }

        await ValidateAsync(dto,
            dto.StartDate != plan.StartDate);

        int totalDays =
            dto.EndDate.DayNumber - dto.StartDate.DayNumber + 1;

        bool invalidActivity = await _activities.ExistsAsync(a =>
            a.TourPlanId == id && a.DayNumber > totalDays);

        if (invalidActivity)
        {
            throw new ConflictException(
                "Tour duration cannot invalidate existing activities.");
        }

        _mapper.Map(dto, plan);

        plan.Title = dto.Title.Trim();
        plan.UpdatedAt = DateTime.UtcNow;

        _tourPlans.Update(plan);
        await _tourPlans.SaveChangesAsync();

        return await GetByIdAsync(id, userId);
    }

    public async Task<bool> DeleteAsync(
        int id,
        string userId)
    {
        var plan = await _tourPlans.Query()
            .FirstOrDefaultAsync(t =>
                t.Id == id && t.UserId == userId);

        if (plan == null)
            return false;

        if (plan.Status != TourPlanStatus.Draft)
        {
            throw new ConflictException(
                "Only draft tour plans can be deleted.");
        }

        bool hasActivities = await _activities.ExistsAsync(a =>
            a.TourPlanId == id);

        bool hasBudgetItems = await _budgetItems.ExistsAsync(b =>
            b.TourPlanId == id);

        if (hasActivities || hasBudgetItems)
        {
            throw new ConflictException(
                "Tour plan contains linked activities or budget items.");
        }

        _tourPlans.Delete(plan);
        await _tourPlans.SaveChangesAsync();

        return true;
    }

    public async Task<TourPlanDTO?> UpdateStatusAsync(
        int id,
        string userId,
        TourPlanStatus status)
    {
        var plan = await _tourPlans.Query()
            .FirstOrDefaultAsync(t =>
                t.Id == id && t.UserId == userId);

        if (plan == null)
            return null;

        if (!Enum.IsDefined(status))
        {
            throw new ArgumentException(
                "Invalid tour plan status.");
        }

        if (plan.Status == status)
            return await GetByIdAsync(id, userId);

        bool validTransition = plan.Status switch
        {
            TourPlanStatus.Draft =>
                status == TourPlanStatus.Planned ||
                status == TourPlanStatus.Cancelled,

            TourPlanStatus.Planned =>
                status == TourPlanStatus.Completed ||
                status == TourPlanStatus.Cancelled,

            _ => false
        };

        if (!validTransition)
        {
            throw new ConflictException(
                "Invalid tour plan status transition.");
        }

        plan.Status = status;
        plan.UpdatedAt = DateTime.UtcNow;

        _tourPlans.Update(plan);
        await _tourPlans.SaveChangesAsync();

        return await GetByIdAsync(id, userId);
    }

    private async Task ValidateAsync(
        CreateTourPlanDTO dto,
        bool validateStartDate)
    {
        var today = DateOnly.FromDateTime(
            DateTime.UtcNow.AddHours(6));

        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");

        if (validateStartDate && dto.StartDate < today)
            throw new ArgumentException(
                "Start date cannot be in the past.");

        if (dto.EndDate < dto.StartDate)
            throw new ArgumentException(
                "End date cannot precede start date.");

        if (dto.TravelerCount < 1)
            throw new ArgumentException(
                "Traveler count must be positive.");

        if (dto.BudgetLimit < 0)
            throw new ArgumentException(
                "Budget limit cannot be negative.");

        if (!Enum.IsDefined(dto.TravelStyle))
            throw new ArgumentException("Invalid travel style.");

        if (dto.PreferredTransport.HasValue &&
            !Enum.IsDefined(dto.PreferredTransport.Value))
        {
            throw new ArgumentException(
                "Invalid transport type.");
        }

        if (!await _destinations.ExistsAsync(d =>
            d.Id == dto.DestinationId))
        {
            throw new ArgumentException(
                "Destination not found.");
        }

        if (!await _districts.ExistsAsync(d =>
            d.Id == dto.StartingDistrictId))
        {
            throw new ArgumentException(
                "Starting district not found.");
        }
    }
}