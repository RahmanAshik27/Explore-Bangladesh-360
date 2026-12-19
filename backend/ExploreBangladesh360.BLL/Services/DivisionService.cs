using AutoMapper;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.BLL.Services;

public class DivisionService : IDivisionService
{
    private readonly IGenericRepository<Division> _repository;
    private readonly IGenericRepository<District> _districtRepository;
    private readonly IMapper _mapper;

    public DivisionService(
        IGenericRepository<Division> repository,
        IGenericRepository<District> districtRepository,
        IMapper mapper)
    {
        _repository = repository;
        _districtRepository = districtRepository;
        _mapper = mapper;
    }

    public async Task<List<DivisionDTO>> GetAllAsync()
    {
        var divisions = await _repository.Query()
            .OrderBy(d => d.Name)
            .ToListAsync();

        return _mapper.Map<List<DivisionDTO>>(divisions);
    }

    public async Task<DivisionDTO?> GetByIdAsync(int id)
    {
        var division = await _repository.GetByIdAsync(id);

        if (division == null)
            return null;

        return _mapper.Map<DivisionDTO>(division);
    }

    public async Task<DivisionDTO> CreateAsync(
        DivisionRequestDTO dto)
    {
        var name = dto.Name.Trim();

        if (await _repository.ExistsAsync(d => d.Name == name))
        {
            throw new ConflictException(
                "Division already exists.");
        }

        var division = _mapper.Map<Division>(dto);
        division.Name = name;

        await _repository.AddAsync(division);
        await _repository.SaveChangesAsync();

        return _mapper.Map<DivisionDTO>(division);
    }

    public async Task<DivisionDTO?> UpdateAsync(
        int id, DivisionRequestDTO dto)
    {
        var division = await _repository.GetByIdAsync(id);

        if (division == null)
            return null;

        var name = dto.Name.Trim();

        if (await _repository.ExistsAsync(
            d => d.Name == name && d.Id != id))
        {
            throw new ConflictException(
                "Division already exists.");
        }

        _mapper.Map(dto, division);
        division.Name = name;

        _repository.Update(division);
        await _repository.SaveChangesAsync();

        return _mapper.Map<DivisionDTO>(division);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var division = await _repository.GetByIdAsync(id);

        if (division == null)
            return false;

        if (await _districtRepository.ExistsAsync(
            d => d.DivisionId == id))
        {
            throw new ConflictException(
                "Cannot delete a division containing districts.");
        }

        _repository.Delete(division);
        await _repository.SaveChangesAsync();

        return true;
    }
}