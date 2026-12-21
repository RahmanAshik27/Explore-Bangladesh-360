using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IPackageBookingService
{
    Task<PackageBookingDTO> CreateAsync(
        string userId, CreatePackageBookingDTO dto);

    Task<PagedResult<PackageBookingDTO>> GetMineAsync(
        string userId, PaginationRequest request);

    Task<PagedResult<PackageBookingDTO>> GetCompanyAsync(
        string userId, PaginationRequest request);

    Task<PackageBookingDTO> GetByIdAsync(
        int id, string userId);

    Task<PackageBookingDTO> ChangeStatusAsync(
        int id, string userId, BookingStatus status,
        UpdatePackageBookingStatusDTO dto);
}
