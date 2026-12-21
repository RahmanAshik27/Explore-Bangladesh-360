using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class PackageMedia
{
    public int Id { get; set; }

    public int TourPackageId { get; set; }

    public string MediaUrl { get; set; } = string.Empty;

    public MediaType MediaType { get; set; }
        = MediaType.Image;

    public string? Caption { get; set; }

    public string? AltText { get; set; }

    public string? Attribution { get; set; }

    public string? License { get; set; }

    public bool IsCover { get; set; }

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public TourPackage TourPackage { get; set; } = null!;
}
