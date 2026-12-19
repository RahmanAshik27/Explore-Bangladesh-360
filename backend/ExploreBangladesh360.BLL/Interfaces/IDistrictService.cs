using ExploreBangladesh360.BLL.DTOs;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IDistrictService
{
    Task<List<DistrictDTO>> GetAllAsync(
        int? divisionId = null);

    Task<DistrictDTO?> GetByIdAsync(int id);

    Task<DistrictDTO> CreateAsync(DistrictRequestDTO dto);

    Task<DistrictDTO?> UpdateAsync(
        int id, DistrictRequestDTO dto);

    Task<bool> DeleteAsync(int id);
}