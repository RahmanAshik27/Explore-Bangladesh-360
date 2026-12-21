using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IPackageMediaService
{
    Task<List<PackageMediaDTO>> GetAllAsync(int packageId);

    Task<PackageMediaDTO> CreateAsync(
        int packageId, string userId, CreatePackageMediaDTO dto);

    Task<PackageMediaDTO> SetCoverAsync(int id, string userId);

    Task DeleteAsync(int id, string userId);
}
