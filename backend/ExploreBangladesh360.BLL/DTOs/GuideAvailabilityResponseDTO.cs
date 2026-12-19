
namespace ExploreBangladesh360.BLL.DTOs;

public class GuideAvailabilityResponseDTO
{
    public int Id { get; set; }

    public int GuideProfileId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsAvailable { get; set; }
}
