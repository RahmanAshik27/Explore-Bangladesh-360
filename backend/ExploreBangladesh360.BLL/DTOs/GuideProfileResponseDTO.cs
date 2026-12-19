
namespace ExploreBangladesh360.BLL.DTOs;

public class GuideProfileResponseDTO
{
    public int Id { get; set; }

    public string GuideName { get; set; } = string.Empty;

    public string? ProfileImageUrl { get; set; }

    public string Bio { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }

    public decimal DailyRate { get; set; }

    public int MaxGroupSize { get; set; }
}
