using AutoMapper;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.Services;

public class DestinationMediaService : IDestinationMediaService
{
    private readonly IGenericRepository<DestinationMedia> _repository;
    private readonly IGenericRepository<Destination> _destinationRepository;
    private readonly IMapper _mapper;

    public DestinationMediaService(
        IGenericRepository<DestinationMedia> repository,
        IGenericRepository<Destination> destinationRepository,
        IMapper mapper)
    {
        _repository = repository;
        _destinationRepository = destinationRepository;
        _mapper = mapper;
    }

    public async Task<List<DestinationMediaDTO>?> GetAllAsync(
        int destinationId,
        bool includeUnpublished = false)
    {
        var destinationExists = await _destinationRepository.ExistsAsync(
            d => d.Id == destinationId &&
                 (includeUnpublished ||
                  (d.IsPublished && d.Category.IsActive)));

        if (!destinationExists)
            return null;

        var query = _repository.Query()
            .Where(m => m.DestinationId == destinationId);

        if (!includeUnpublished)
        {
            query = query.Where(m =>
                m.Destination.IsPublished &&
                m.Destination.Category.IsActive);
        }

        var media = await query
            .OrderBy(m => m.SortOrder)
            .ThenBy(m => m.Id)
            .ToListAsync();

        return _mapper.Map<List<DestinationMediaDTO>>(media);
    }

    public async Task<DestinationMediaDTO?> GetByIdAsync(
        int destinationId,
        int mediaId,
        bool includeUnpublished = false)
    {
        var query = _repository.Query()
            .Where(m => m.Id == mediaId &&
                        m.DestinationId == destinationId);

        if (!includeUnpublished)
        {
            query = query.Where(m =>
                m.Destination.IsPublished &&
                m.Destination.Category.IsActive);
        }

        var media = await query.FirstOrDefaultAsync();

        if (media == null)
            return null;

        return _mapper.Map<DestinationMediaDTO>(media);
    }

    public async Task<DestinationMediaDTO?> CreateAsync(
        int destinationId,
        DestinationMediaRequestDTO dto)
    {
        if (!await _destinationRepository.ExistsAsync(
            d => d.Id == destinationId))
        {
            return null;
        }

        await ValidateRequestAsync(destinationId, dto);

        var media = _mapper.Map<DestinationMedia>(dto);

        media.DestinationId = destinationId;
        media.MediaUrl = dto.MediaUrl.Trim();
        media.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(media);
        await _repository.SaveChangesAsync();

        return _mapper.Map<DestinationMediaDTO>(media);
    }

    public async Task<DestinationMediaDTO?> UpdateAsync(
        int destinationId,
        int mediaId,
        DestinationMediaRequestDTO dto)
    {
        var media = await _repository.GetByIdAsync(mediaId);

        if (media == null || media.DestinationId != destinationId)
            return null;

        await ValidateRequestAsync(destinationId, dto, mediaId);

        _mapper.Map(dto, media);
        media.MediaUrl = dto.MediaUrl.Trim();

        _repository.Update(media);
        await _repository.SaveChangesAsync();

        return _mapper.Map<DestinationMediaDTO>(media);
    }

    public async Task<bool> DeleteAsync(
        int destinationId,
        int mediaId)
    {
        var media = await _repository.GetByIdAsync(mediaId);

        if (media == null || media.DestinationId != destinationId)
            return false;

        _repository.Delete(media);
        await _repository.SaveChangesAsync();

        return true;
    }

    private async Task ValidateRequestAsync(
        int destinationId,
        DestinationMediaRequestDTO dto,
        int? excludedId = null)
    {
        if (!Uri.TryCreate(dto.MediaUrl.Trim(),
                UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps ||
            string.IsNullOrWhiteSpace(uri.Host) ||
            !string.IsNullOrEmpty(uri.UserInfo))
        {
            throw new ValidationException(
                "A valid HTTPS media URL is required.");
        }

        if (!Enum.IsDefined(dto.MediaType))
        {
            throw new ValidationException(
                "Invalid media type.");
        }

        if (dto.IsCover && dto.MediaType != MediaType.Image)
        {
            throw new ValidationException(
                "Only images can be used as cover media.");
        }

        if (dto.IsCover &&
            await _repository.ExistsAsync(m =>
                m.DestinationId == destinationId &&
                m.IsCover &&
                (!excludedId.HasValue || m.Id != excludedId.Value)))
        {
            throw new ConflictException(
                "A cover image already exists.");
        }
    }
}