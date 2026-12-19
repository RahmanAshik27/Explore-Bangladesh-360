using ExploreBangladesh360.BLL.DTOs;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IDestinationMediaService
{
    Task<List<DestinationMediaDTO>?> GetAllAsync(
        int destinationId,
        bool includeUnpublished = false);

    Task<DestinationMediaDTO?> GetByIdAsync(
        int destinationId,
        int mediaId,
        bool includeUnpublished = false);

    Task<DestinationMediaDTO?> CreateAsync(
        int destinationId,
        DestinationMediaRequestDTO dto);

    Task<DestinationMediaDTO?> UpdateAsync(
        int destinationId,
        int mediaId,
        DestinationMediaRequestDTO dto);

    Task<bool> DeleteAsync(
        int destinationId,
        int mediaId);
}