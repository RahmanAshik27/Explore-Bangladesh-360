
using ExploreBangladesh360.BLL.DTOs;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IGuideAvailabilityService
{
    // Public: View a guide's availability periods
    Task<IReadOnlyList<GuideAvailabilityResponseDTO>>
        GetByGuideIdAsync(int guideProfileId);

    // Guide: View their own availability periods
    Task<IReadOnlyList<GuideAvailabilityResponseDTO>>
        GetMyAvailabilityAsync(string guideUserId);

    // Guide: Add or update an availability period
    Task<GuideAvailabilityResponseDTO>
        SetMyAvailabilityAsync(
            string guideUserId,
            UpdateGuideAvailabilityDTO dto);
}
