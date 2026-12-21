using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface ITourCompanyService
{
    Task<TourCompanyDetailsDTO> CreateAsync(
        string userId, CreateTourCompanyDTO dto);

    Task<PagedResult<TourCompanyDTO>> GetAllAsync(
        TourCompanyFilterDTO filter);

    Task<TourCompanyDTO> GetByIdAsync(int id);

    Task<PagedResult<TourCompanyDetailsDTO>> GetMineAsync(
        string userId, TourCompanyFilterDTO filter);

    Task<PagedResult<TourCompanyDetailsDTO>> GetPendingAsync(
        string adminId, TourCompanyFilterDTO filter);

    Task<TourCompanyDetailsDTO> UpdateAsync(
        int id, string userId, UpdateTourCompanyDTO dto);

    Task<TourCompanyDetailsDTO> ReviewAsync(
        int id, string adminId, VerificationStatus status,
        ReviewTourCompanyDTO dto);
}
