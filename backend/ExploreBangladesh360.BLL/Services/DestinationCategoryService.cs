using AutoMapper;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.BLL.Services;

public class DestinationCategoryService : IDestinationCategoryService
{
    private readonly IGenericRepository<DestinationCategory> _repository;
    private readonly IGenericRepository<Destination> _destinationRepository;
    private readonly IMapper _mapper;

    public DestinationCategoryService(
        IGenericRepository<DestinationCategory> repository,
        IGenericRepository<Destination> destinationRepository,
        IMapper mapper)
    {
        _repository = repository;
        _destinationRepository = destinationRepository;
        _mapper = mapper;
    }

    public async Task<List<DestinationCategoryDTO>> GetAllAsync(
        bool includeInactive = false)
    {
        var query = _repository.Query();

        if (!includeInactive)
        {
            query = query.Where(c => c.IsActive);
        }

        var categories = await query
            .OrderBy(c => c.Name)
            .ToListAsync();

        return _mapper.Map<List<DestinationCategoryDTO>>(categories);
    }

    public async Task<DestinationCategoryDTO?> GetByIdAsync(
        int id, bool includeInactive = false)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return null;

        if (!includeInactive && !category.IsActive)
            return null;

        return _mapper.Map<DestinationCategoryDTO>(category);
    }

    public async Task<DestinationCategoryDTO> CreateAsync(
        DestinationCategoryRequestDTO dto)
    {
        var name = dto.Name.Trim();

        if (await _repository.ExistsAsync(c => c.Name == name))
        {
            throw new ConflictException(
                "Destination category already exists.");
        }

        var category = _mapper.Map<DestinationCategory>(dto);
        category.Name = name;

        await _repository.AddAsync(category);
        await _repository.SaveChangesAsync();

        return _mapper.Map<DestinationCategoryDTO>(category);
    }

    public async Task<DestinationCategoryDTO?> UpdateAsync(
        int id, DestinationCategoryRequestDTO dto)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return null;

        var name = dto.Name.Trim();

        if (await _repository.ExistsAsync(
            c => c.Name == name && c.Id != id))
        {
            throw new ConflictException(
                "Destination category already exists.");
        }

        _mapper.Map(dto, category);
        category.Name = name;

        _repository.Update(category);
        await _repository.SaveChangesAsync();

        return _mapper.Map<DestinationCategoryDTO>(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return false;

        if (await _destinationRepository.ExistsAsync(
            d => d.CategoryId == id))
        {
            throw new ConflictException(
                "Cannot delete a category containing destinations.");
        }

        _repository.Delete(category);
        await _repository.SaveChangesAsync();

        return true;
    }
}