
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IGuideProfileService
{

    Task<GuideProfileResponseDTO> PublishMyProfileAsync(string userId);


    // Public guide search with filtering and pagination
    Task<PagedResult<GuideProfileResponseDTO>> SearchAsync(
        GuideSearchRequestDTO request);

    // Public guide profile details
    Task<GuideProfileResponseDTO?> GetByIdAsync(
        int guideProfileId);

    // Approved guide views their own profile
    Task<GuideProfileResponseDTO?> GetMyProfileAsync(
        string userId);

    // Approved guide updates their own profile
    Task<GuideProfileResponseDTO> UpdateMyProfileAsync(
        string userId,
        UpdateGuideProfileDTO dto);
}

