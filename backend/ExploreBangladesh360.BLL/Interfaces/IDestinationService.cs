using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IDestinationService
{
    Task<PagedResult<DestinationListDTO>> GetAllAsync(
        DestinationFilterDTO filter,
        bool includeUnpublished = false);

    Task<DestinationDTO?> GetByIdAsync(
        int id, bool includeUnpublished = false);

    Task<DestinationDTO> CreateAsync(DestinationRequestDTO dto);

    Task<DestinationDTO?> UpdateAsync(
        int id, DestinationRequestDTO dto);

    Task<DestinationDTO?> SetPublishedAsync(
        int id, bool isPublished);

    Task<bool> DeleteAsync(int id);
}