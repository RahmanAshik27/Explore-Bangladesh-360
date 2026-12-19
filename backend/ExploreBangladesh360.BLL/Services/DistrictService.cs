using AutoMapper;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.Services;

public class DistrictService : IDistrictService
{
    private readonly IGenericRepository<District> _repository;
    private readonly IGenericRepository<Division> _divisionRepository;
    private readonly IGenericRepository<Destination> _destinationRepository;
    private readonly IMapper _mapper;

    public DistrictService(
        IGenericRepository<District> repository,
        IGenericRepository<Division> divisionRepository,
        IGenericRepository<Destination> destinationRepository,
        IMapper mapper)
    {
        _repository = repository;
        _divisionRepository = divisionRepository;
        _destinationRepository = destinationRepository;
        _mapper = mapper;
    }

    public async Task<List<DistrictDTO>> GetAllAsync(
        int? divisionId = null)
    {
        var query = _repository.Query();

        if (divisionId.HasValue)
        {
            query = query.Where(
                d => d.DivisionId == divisionId.Value);
        }

        var districts = await query
            .OrderBy(d => d.Name)
            .ThenBy(d => d.Id)
            .ToListAsync();

        return _mapper.Map<List<DistrictDTO>>(districts);
    }

    public async Task<DistrictDTO?> GetByIdAsync(int id)
    {
        var district = await _repository.GetByIdAsync(id);

        if (district == null)
            return null;

        return _mapper.Map<DistrictDTO>(district);
    }

    public async Task<DistrictDTO> CreateAsync(
        DistrictRequestDTO dto)
    {
        if (!await _divisionRepository.ExistsAsync(
            d => d.Id == dto.DivisionId))
        {
            throw new ValidationException(
                "Division does not exist.");
        }

        var name = dto.Name.Trim();

        if (await _repository.ExistsAsync(
            d => d.DivisionId == dto.DivisionId &&
                 d.Name == name))
        {
            throw new ConflictException(
                "District already exists in this division.");
        }

        var district = _mapper.Map<District>(dto);
        district.Name = name;

        await _repository.AddAsync(district);
        await _repository.SaveChangesAsync();

        return _mapper.Map<DistrictDTO>(district);
    }

    public async Task<DistrictDTO?> UpdateAsync(
        int id, DistrictRequestDTO dto)
    {
        var district = await _repository.GetByIdAsync(id);

        if (district == null)
            return null;

        if (!await _divisionRepository.ExistsAsync(
            d => d.Id == dto.DivisionId))
        {
            throw new ValidationException(
                "Division does not exist.");
        }

        var name = dto.Name.Trim();

        if (await _repository.ExistsAsync(
            d => d.DivisionId == dto.DivisionId &&
                 d.Name == name &&
                 d.Id != id))
        {
            throw new ConflictException(
                "District already exists in this division.");
        }

        _mapper.Map(dto, district);
        district.Name = name;

        _repository.Update(district);
        await _repository.SaveChangesAsync();

        return _mapper.Map<DistrictDTO>(district);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var district = await _repository.GetByIdAsync(id);

        if (district == null)
            return false;

        if (await _destinationRepository.ExistsAsync(
            d => d.DistrictId == id))
        {
            throw new ConflictException(
                "Cannot delete a district containing destinations.");
        }

        _repository.Delete(district);
        await _repository.SaveChangesAsync();

        return true;
    }
}