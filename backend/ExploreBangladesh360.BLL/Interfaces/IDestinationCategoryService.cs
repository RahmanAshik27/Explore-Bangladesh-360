using ExploreBangladesh360.BLL.DTOs;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IDestinationCategoryService
{
    Task<List<DestinationCategoryDTO>> GetAllAsync(
        bool includeInactive = false);

    Task<DestinationCategoryDTO?> GetByIdAsync(
        int id, bool includeInactive = false);

    Task<DestinationCategoryDTO> CreateAsync(
        DestinationCategoryRequestDTO dto);

    Task<DestinationCategoryDTO?> UpdateAsync(
        int id, DestinationCategoryRequestDTO dto);

    Task<bool> DeleteAsync(int id);
}