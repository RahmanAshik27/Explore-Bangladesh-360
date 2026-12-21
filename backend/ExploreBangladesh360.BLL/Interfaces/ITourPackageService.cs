using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface ITourPackageService
{
    Task<PagedResult<TourPackageDTO>> GetAllAsync(
        TourPackageFilterDTO filter);

    Task<TourPackageDTO> GetByIdAsync(int id);

    Task<PagedResult<TourPackageDTO>> GetMineAsync(
        string userId, TourPackageFilterDTO filter);

    Task<TourPackageDTO> CreateAsync(
        string userId, CreateTourPackageDTO dto);

    Task<TourPackageDTO> UpdateAsync(
        int id, string userId, UpdateTourPackageDTO dto);

    Task DeleteAsync(int id, string userId);

    Task<TourPackageDTO> SetPublishedAsync(
        int id, string userId, bool published);
}
