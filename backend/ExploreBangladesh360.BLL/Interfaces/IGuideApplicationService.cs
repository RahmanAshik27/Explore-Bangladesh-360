
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IGuideApplicationService
{
    // Tourist submits an application
    Task<GuideApplicationResponseDTO> ApplyAsync(
        string userId,
        CreateGuideApplicationDTO dto);

    // Tourist views their own applications
    Task<IReadOnlyList<GuideApplicationResponseDTO>>
        GetMyApplicationsAsync(string userId);

    // Admin views applications, optionally filtered by status
    Task<IReadOnlyList<GuideApplicationResponseDTO>>
        GetAllAsync(VerificationStatus? status = null);

    // Admin approves an application
    Task<GuideApplicationResponseDTO> ApproveAsync(
        int applicationId,
        string adminUserId,
        ReviewGuideApplicationDTO dto);

    // Admin rejects an application
    Task<GuideApplicationResponseDTO> RejectAsync(
        int applicationId,
        string adminUserId,
        ReviewGuideApplicationDTO dto);
}
