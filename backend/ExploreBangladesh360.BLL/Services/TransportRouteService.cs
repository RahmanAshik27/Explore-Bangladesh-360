using AutoMapper;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.TourPlanner;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.BLL.Services;

public class TransportRouteService : ITransportRouteService
{
    private readonly IGenericRepository<TransportRoute> _routes;
    private readonly IGenericRepository<District> _districts;
    private readonly IGenericRepository<Destination> _destinations;
    private readonly IGenericRepository<ItineraryActivity> _activities;
    private readonly IMapper _mapper;

    public TransportRouteService(
        IGenericRepository<TransportRoute> routes,
        IGenericRepository<District> districts,
        IGenericRepository<Destination> destinations,
        IGenericRepository<ItineraryActivity> activities,
        IMapper mapper)
    {
        _routes = routes;
        _districts = districts;
        _destinations = destinations;
        _activities = activities;
        _mapper = mapper;
    }

    public async Task<PagedResult<TransportRouteDTO>> GetAllAsync(
        TransportRouteFilterDTO filter)
    {
        if (filter.MinFare.HasValue &&
            filter.MaxFare.HasValue &&
            filter.MinFare.Value > filter.MaxFare.Value)
        {
            throw new ArgumentException(
                "Invalid fare range.");
        }

        var query = _routes.Query()
            .AsNoTracking()
            .Include(r => r.FromDistrict)
            .Include(r => r.ToDistrict)
            .Include(r => r.Destination)
            .Where(r => r.IsActive);

        if (filter.FromDistrictId.HasValue)
        {
            query = query.Where(r =>
                r.FromDistrictId == filter.FromDistrictId.Value);
        }

        if (filter.ToDistrictId.HasValue)
        {
            query = query.Where(r =>
                r.ToDistrictId == filter.ToDistrictId.Value);
        }

        if (filter.DestinationId.HasValue)
        {
            query = query.Where(r =>
                r.DestinationId == filter.DestinationId.Value);
        }

        if (filter.TransportType.HasValue)
        {
            query = query.Where(r =>
                r.TransportType == filter.TransportType.Value);
        }

        if (filter.MinFare.HasValue)
        {
            query = query.Where(r =>
                (r.MaxFare ?? r.MinFare) >= filter.MinFare.Value);
        }

        if (filter.MaxFare.HasValue)
        {
            query = query.Where(r =>
                (r.MinFare ?? r.MaxFare) <= filter.MaxFare.Value);
        }

        var result = await query
            .OrderBy(r => r.FromDistrictId)
            .ThenBy(r => r.ToDistrictId)
            .ThenBy(r => r.TransportType)
            .ThenBy(r => r.Id)
            .ToPagedResultAsync(filter);

        return new PagedResult<TransportRouteDTO>
        {
            Items = _mapper.Map<List<TransportRouteDTO>>(result.Items),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<TransportRouteDTO?> GetByIdAsync(int id)
    {
        return await GetRouteAsync(id, false);
    }

    public async Task<TransportRouteDTO> CreateAsync(
        CreateTransportRouteDTO dto)
    {
        await ValidateAsync(dto);

        var route = _mapper.Map<TransportRoute>(dto);

        route.CreatedAt = DateTime.UtcNow;
        route.LastVerifiedAt = NormalizeDate(dto.LastVerifiedAt);

        await _routes.AddAsync(route);
        await _routes.SaveChangesAsync();

        return (await GetRouteAsync(route.Id, true))!;
    }

    public async Task<TransportRouteDTO?> UpdateAsync(
        int id,
        UpdateTransportRouteDTO dto)
    {
        var route = await _routes.GetByIdAsync(id);

        if (route == null)
            return null;

        await ValidateAsync(dto);

        _mapper.Map(dto, route);

        route.UpdatedAt = DateTime.UtcNow;
        route.LastVerifiedAt = NormalizeDate(dto.LastVerifiedAt);

        _routes.Update(route);
        await _routes.SaveChangesAsync();

        return await GetRouteAsync(id, true);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var route = await _routes.GetByIdAsync(id);

        if (route == null)
            return false;

        bool isLinked = await _activities.ExistsAsync(a =>
            a.TransportRouteId == id);

        if (isLinked)
        {
            route.IsActive = false;
            route.UpdatedAt = DateTime.UtcNow;

            _routes.Update(route);
        }
        else
        {
            _routes.Delete(route);
        }

        await _routes.SaveChangesAsync();

        return true;
    }

    private async Task<TransportRouteDTO?> GetRouteAsync(
        int id,
        bool includeInactive)
    {
        var route = await _routes.Query()
            .AsNoTracking()
            .Include(r => r.FromDistrict)
            .Include(r => r.ToDistrict)
            .Include(r => r.Destination)
            .FirstOrDefaultAsync(r =>
                r.Id == id &&
                (includeInactive || r.IsActive));

        return route == null
            ? null
            : _mapper.Map<TransportRouteDTO>(route);
    }

    private async Task ValidateAsync(
        CreateTransportRouteDTO dto)
    {
        if (!await _districts.ExistsAsync(d =>
            d.Id == dto.FromDistrictId))
        {
            throw new ArgumentException(
                "Origin district not found.");
        }

        if (!await _districts.ExistsAsync(d =>
            d.Id == dto.ToDistrictId))
        {
            throw new ArgumentException(
                "Destination district not found.");
        }

        if (dto.DestinationId.HasValue &&
            !await _destinations.ExistsAsync(d =>
                d.Id == dto.DestinationId.Value))
        {
            throw new ArgumentException(
                "Tourist destination not found.");
        }

        if (!Enum.IsDefined(dto.TransportType))
            throw new ArgumentException(
                "Invalid transport type.");

        if (!Enum.IsDefined(dto.FareBasis))
            throw new ArgumentException(
                "Invalid fare basis.");

        if (dto.DistanceKm.HasValue &&
            dto.DistanceKm.Value <= 0)
        {
            throw new ArgumentException(
                "Distance must be positive.");
        }

        if (dto.EstimatedDurationMinutes.HasValue &&
            dto.EstimatedDurationMinutes.Value <= 0)
        {
            throw new ArgumentException(
                "Duration must be positive.");
        }

        if (dto.MinFare < 0 || dto.MaxFare < 0)
            throw new ArgumentException(
                "Fare cannot be negative.");

        if (dto.MinFare.HasValue &&
            dto.MaxFare.HasValue &&
            dto.MaxFare.Value < dto.MinFare.Value)
        {
            throw new ArgumentException(
                "Maximum fare cannot be less than minimum fare.");
        }

        ValidateUrl(dto.BookingUrl);
        ValidateUrl(dto.SourceUrl);

        var verifiedAt = NormalizeDate(dto.LastVerifiedAt);

        if (verifiedAt.HasValue &&
            verifiedAt.Value > DateTime.UtcNow)
        {
            throw new ArgumentException(
                "Verification date cannot be in the future.");
        }
    }

    private static void ValidateUrl(string? url)
    {
        if (url == null)
            return;

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException(
                "Only valid HTTP or HTTPS URLs are allowed.");
        }
    }

    private static DateTime? NormalizeDate(DateTime? date)
    {
        if (!date.HasValue)
            return null;

        return date.Value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(date.Value, DateTimeKind.Utc)
            : date.Value.ToUniversalTime();
    }
}