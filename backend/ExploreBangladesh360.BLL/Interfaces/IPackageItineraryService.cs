using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IPackageItineraryService
{
    Task<List<PackageItineraryDTO>> GetAllAsync(int packageId);

    Task<PackageItineraryDTO> CreateAsync(
        int packageId, string userId, CreatePackageItineraryDTO dto);

    Task<PackageItineraryDTO> UpdateAsync(
        int id, string userId, UpdatePackageItineraryDTO dto);

    Task DeleteAsync(int id, string userId);
}
