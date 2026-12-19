using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs;

public class DestinationMediaDTO
{
    public int Id { get; set; }

    public int DestinationId { get; set; }

    public string MediaUrl { get; set; } = string.Empty;

    public MediaType MediaType { get; set; }

    public string? Caption { get; set; }

    public string? AltText { get; set; }

    public string? Attribution { get; set; }

    public string? License { get; set; }

    public bool IsCover { get; set; }

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }
}