using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.Services;

public class DestinationService : IDestinationService
{
    private readonly IGenericRepository<Destination> _repository;
    private readonly IGenericRepository<District> _districtRepository;
    private readonly IGenericRepository<DestinationCategory> _categoryRepository;
    private readonly IGenericRepository<DestinationMedia> _mediaRepository;
    private readonly IMapper _mapper;

    public DestinationService(
        IGenericRepository<Destination> repository,
        IGenericRepository<District> districtRepository,
        IGenericRepository<DestinationCategory> categoryRepository,
        IGenericRepository<DestinationMedia> mediaRepository,
        IMapper mapper)
    {
        _repository = repository;
        _districtRepository = districtRepository;
        _categoryRepository = categoryRepository;
        _mediaRepository = mediaRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<DestinationListDTO>> GetAllAsync(
        DestinationFilterDTO filter,
        bool includeUnpublished = false)
    {
        var query = _repository.Query();

        if (!includeUnpublished)
        {
            query = query.Where(
                d => d.IsPublished && d.Category.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();

            query = query.Where(d =>
                d.Name.Contains(search) ||
                (d.NameBn != null && d.NameBn.Contains(search)) ||
                d.ShortDescription.Contains(search));
        }

        if (filter.DivisionId.HasValue)
        {
            query = query.Where(d =>
                d.District.DivisionId == filter.DivisionId.Value);
        }

        if (filter.DistrictId.HasValue)
        {
            query = query.Where(d =>
                d.DistrictId == filter.DistrictId.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(d =>
                d.CategoryId == filter.CategoryId.Value);
        }

        if (filter.IsFeatured.HasValue)
        {
            query = query.Where(d =>
                d.IsFeatured == filter.IsFeatured.Value);
        }

        if (filter.IsHiddenGem.HasValue)
        {
            query = query.Where(d =>
                d.IsHiddenGem == filter.IsHiddenGem.Value);
        }

        return await query
            .OrderByDescending(d => d.IsFeatured)
            .ThenBy(d => d.Name)
            .ThenBy(d => d.Id)
            .ProjectTo<DestinationListDTO>(
                _mapper.ConfigurationProvider)
            .ToPagedResultAsync(filter);
    }

    public async Task<DestinationDTO?> GetByIdAsync(
        int id, bool includeUnpublished = false)
    {
        var query = _repository.Query()
            .Where(d => d.Id == id);

        if (!includeUnpublished)
        {
            query = query.Where(
                d => d.IsPublished && d.Category.IsActive);
        }

        return await query
            .ProjectTo<DestinationDTO>(
                _mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<DestinationDTO> CreateAsync(
        DestinationRequestDTO dto)
    {
        await ValidateRequestAsync(dto);

        var destination = _mapper.Map<Destination>(dto);

        destination.Name = dto.Name.Trim();
        destination.IsPublished = false;
        destination.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(destination);
        await _repository.SaveChangesAsync();

        return await GetByIdAsync(destination.Id, true)
            ?? throw new InvalidOperationException(
                "Destination could not be loaded.");
    }

    public async Task<DestinationDTO?> UpdateAsync(
        int id, DestinationRequestDTO dto)
    {
        var destination = await _repository.GetByIdAsync(id);

        if (destination == null)
            return null;

        await ValidateRequestAsync(dto, id);

        _mapper.Map(dto, destination);

        destination.Name = dto.Name.Trim();
        destination.UpdatedAt = DateTime.UtcNow;

        _repository.Update(destination);
        await _repository.SaveChangesAsync();

        return await GetByIdAsync(id, true);
    }

    public async Task<DestinationDTO?> SetPublishedAsync(
        int id, bool isPublished)
    {
        var destination = await _repository.GetByIdAsync(id);

        if (destination == null)
            return null;

        if (isPublished &&
            !await _categoryRepository.ExistsAsync(c =>
                c.Id == destination.CategoryId && c.IsActive))
        {
            throw new ValidationException(
                "An inactive category cannot be published.");
        }

        destination.IsPublished = isPublished;
        destination.UpdatedAt = DateTime.UtcNow;

        _repository.Update(destination);
        await _repository.SaveChangesAsync();

        return await GetByIdAsync(id, true);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var destination = await _repository.GetByIdAsync(id);

        if (destination == null)
            return false;

        if (await _mediaRepository.ExistsAsync(
            m => m.DestinationId == id))
        {
            throw new ConflictException(
                "Remove destination media before deleting.");
        }

        _repository.Delete(destination);
        await _repository.SaveChangesAsync();

        return true;
    }

    private async Task ValidateRequestAsync(
        DestinationRequestDTO dto, int? excludedId = null)
    {
        if (!await _districtRepository.ExistsAsync(
            d => d.Id == dto.DistrictId))
        {
            throw new ValidationException(
                "District does not exist.");
        }

        if (!await _categoryRepository.ExistsAsync(
            c => c.Id == dto.CategoryId && c.IsActive))
        {
            throw new ValidationException(
                "Active category does not exist.");
        }

        var name = dto.Name.Trim();

        if (await _repository.ExistsAsync(d =>
            d.Name == name &&
            d.DistrictId == dto.DistrictId &&
            d.CategoryId == dto.CategoryId &&
            (!excludedId.HasValue || d.Id != excludedId.Value)))
        {
            throw new ConflictException(
                "Destination already exists in this district and category.");
        }

        if (dto.Latitude.HasValue != dto.Longitude.HasValue)
        {
            throw new ValidationException(
                "Latitude and longitude must be provided together.");
        }

        if (dto.LastVerifiedAt.HasValue &&
            (dto.LastVerifiedAt.Value.Kind != DateTimeKind.Utc ||
             dto.LastVerifiedAt.Value > DateTime.UtcNow))
        {
            throw new ValidationException(
                "Last verified date must be a valid UTC date.");
        }
    }
}