using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IPackageDepartureService
{
    Task<List<PackageDepartureDTO>> GetAllAsync(int packageId);

    Task<PackageDepartureDTO> CreateAsync(
        int packageId, string userId, CreatePackageDepartureDTO dto);

    Task<PackageDepartureDTO> UpdateAsync(
        int id, string userId, UpdatePackageDepartureDTO dto);

    Task<PackageDepartureDTO> CancelAsync(
        int id, string userId);
}
