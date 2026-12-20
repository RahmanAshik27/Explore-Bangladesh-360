using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.TourPlanner;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface ITransportRouteService
{
    Task<PagedResult<TransportRouteDTO>> GetAllAsync(
        TransportRouteFilterDTO filter);

    Task<TransportRouteDTO?> GetByIdAsync(int id);

    Task<TransportRouteDTO> CreateAsync(
        CreateTransportRouteDTO dto);

    Task<TransportRouteDTO?> UpdateAsync(
        int id,
        UpdateTransportRouteDTO dto);

    Task<bool> DeleteAsync(int id);
}